"""置物櫃模型（深井協議）：用 Blender 背景模式執行，產生 .blend、Unity 用的 FBX 和預覽圖。

    blender --background --factory-startup --python locker_build.py -- <預覽圖資料夾>

改尺寸就改下面的常數再跑一次。鏽斑是用 Cycles 把程序紋理烘成貼圖（Textures/Locker_Paint.png），
只用在外漆材質 LockerPaint；鏽的多寡調 RUST_THRESHOLD。座標：Blender 的 -Y 是櫃子正面（匯出後在 Unity 是 +Z），
原點在櫃子底面中心。門是獨立物件 Door，原點在鉸鏈（正面左側邊緣），Unity 繞本地 Y 轉就能開門。
"""
import math
import os
import sys

import bmesh
import bpy
from mathutils import Euler, Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", ".."))
BLEND_PATH = os.path.join(HERE, "Locker.blend")
FBX_PATH = os.path.join(REPO, "Abyss", "Assets", "Art", "Models", "Locker.fbx")
TEX_PATH = os.path.join(os.path.dirname(FBX_PATH), "Textures", "Locker_Paint.png")
PREVIEW_DIR = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else HERE

# ---- 尺寸（公尺）----
W, D, H = 0.90, 0.75, 2.05   # 寬、深、高（不含頂蓋）
P = 0.06                     # 底座高
T = 0.018                    # 鐵皮厚
FW, FH = 0.025, 0.05         # 門框立柱寬、上下框高
DT = 0.02                    # 門厚
F = -D / 2                   # 正面的 y
X_HINGE = -W / 2 + FW + 0.002
DOOR_W = W - 2 * FW - 0.004
Z0, Z1 = P + FH + 0.002, H - FH - 0.002
STILE = 0.10                 # 門板左右實心寬
LOUVER_UPPER = (1.40, 1.78, 7)  # 視線高度的百葉：下緣、上緣、片數
LOUVER_LOWER = (0.30, 0.50, 4)

TEX_SIZE = 2048
RUST_THRESHOLD = 0.68        # 越小鏽越多

COLORS = {
    # 名稱: (RGB, metallic, roughness)
    "LockerPaint": ((0.30, 0.37, 0.33), 0.4, 0.55),     # 灰綠烤漆
    "LockerInterior": ((0.13, 0.15, 0.14), 0.2, 0.75),
    "LockerMetal": ((0.55, 0.55, 0.53), 1.0, 0.35),
    "LockerPlate": ((0.78, 0.76, 0.68), 0.0, 0.6),      # 編號牌
}


def make_material(name, rgb, metallic, roughness):
    mat = bpy.data.materials.new(name)
    try:
        mat.use_nodes = True
    except AttributeError:
        pass
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    bsdf = next((n for n in nodes if n.type == "BSDF_PRINCIPLED"), None)
    if bsdf is None:
        bsdf = nodes.new("ShaderNodeBsdfPrincipled")
        out = next((n for n in nodes if n.type == "OUTPUT_MATERIAL"), None) or nodes.new("ShaderNodeOutputMaterial")
        links.new(bsdf.outputs["BSDF"], out.inputs["Surface"])
    bsdf.inputs["Base Color"].default_value = (*rgb, 1.0)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    mat.diffuse_color = (*rgb, 1.0)  # Workbench 預覽用
    return mat


class Part:
    """用 bmesh 把很多個方塊組成一個物件，每個方塊可以指定材質。"""

    def __init__(self, name, origin=(0.0, 0.0, 0.0)):
        self.name = name
        self.origin = Vector(origin)
        self.bm = bmesh.new()
        self.uv = self.bm.loops.layers.uv.new()
        self.materials = []

    def box(self, size, center, material, rot_x_deg=0.0):
        if material not in self.materials:
            self.materials.append(material)
        index = self.materials.index(material)
        before = set(self.bm.faces)
        matrix = Matrix.LocRotScale(Vector(center) - self.origin,
                                    Euler((math.radians(rot_x_deg), 0.0, 0.0)).to_quaternion(),
                                    Vector(size))
        bmesh.ops.create_cube(self.bm, size=1.0, matrix=matrix, calc_uvs=True)
        for face in set(self.bm.faces) - before:
            face.material_index = index

    def build(self, mats):
        mesh = bpy.data.meshes.new(self.name)
        self.bm.to_mesh(mesh)
        self.bm.free()
        for m in self.materials:
            mesh.materials.append(mats[m])
        obj = bpy.data.objects.new(self.name, mesh)
        obj.location = self.origin
        bpy.context.scene.collection.objects.link(obj)
        bevel = obj.modifiers.new("Bevel", "BEVEL")
        bevel.width = 0.003
        bevel.segments = 1
        bevel.limit_method = "ANGLE"
        return obj


def build_body():
    body = Part("Body")
    mid_z, shell_h = P + (H - P) / 2, H - P
    body.box((W, T, shell_h), (0, D / 2 - T / 2, mid_z), "LockerPaint")              # 背板
    for sx in (-1, 1):
        body.box((T, D, shell_h), (sx * (W / 2 - T / 2), 0, mid_z), "LockerPaint")    # 側板
        body.box((FW, T, shell_h), (sx * (W / 2 - FW / 2), F + T / 2, mid_z), "LockerPaint")  # 門框立柱
    body.box((W, D, T), (0, 0, H - T / 2), "LockerPaint")                             # 頂板
    body.box((W, D, T), (0, 0, P + T / 2), "LockerPaint")                             # 底板
    body.box((W + 0.02, D + 0.02, 0.025), (0, 0, H + 0.0125), "LockerPaint")          # 頂蓋
    body.box((W - 0.06, D - 0.06, P), (0, 0, P / 2), "LockerInterior")                # 內縮底座
    body.box((W, T, FH), (0, F + T / 2, H - FH / 2), "LockerPaint")                   # 上框
    body.box((W, T, FH), (0, F + T / 2, P + FH / 2), "LockerPaint")                   # 下框
    body.box((W - 2 * T, D - 2 * T - DT - 0.01, T), (0, (DT + 0.01) / 2, 1.88), "LockerInterior")  # 層板
    body.box((W - 2 * T - 0.1, 0.015, 0.015), (0, D / 2 - T - 0.05, 1.80), "LockerMetal")          # 掛衣桿
    for z in (0.45, 1.75):
        body.box((0.014, 0.014, 0.09), (X_HINGE - 0.004, F - 0.004, z), "LockerMetal")             # 鉸鏈
    return body


def build_door():
    door = Part("Door", origin=(X_HINGE, F, 0.0))
    y = F + DT / 2
    door.box((STILE, DT, Z1 - Z0), (X_HINGE + STILE / 2, y, (Z0 + Z1) / 2), "LockerPaint")
    door.box((STILE, DT, Z1 - Z0), (X_HINGE + DOOR_W - STILE / 2, y, (Z0 + Z1) / 2), "LockerPaint")

    mid_w, mid_x = DOOR_W - 2 * STILE, X_HINGE + DOOR_W / 2
    low, up = LOUVER_LOWER, LOUVER_UPPER
    for z_a, z_b in ((Z0, low[0]), (low[1], up[0]), (up[1], Z1)):                     # 百葉之間的實心門板
        door.box((mid_w, DT, z_b - z_a), (mid_x, y, (z_a + z_b) / 2), "LockerPaint")
    for z_a, z_b, count in (low, up):                                                 # 百葉片：上緣朝內
        step = (z_b - z_a) / count
        for i in range(count):
            door.box((mid_w, 0.006, step * 0.95), (mid_x, y, z_a + (i + 0.5) * step), "LockerPaint", rot_x_deg=-40)

    hx = X_HINGE + DOOR_W - 0.05                                                      # 把手
    door.box((0.035, 0.008, 0.16), (hx, F - 0.004, 1.05), "LockerMetal")
    door.box((0.02, 0.02, 0.13), (hx, F - 0.035, 1.05), "LockerMetal")
    for z in (0.995, 1.105):
        door.box((0.015, 0.03, 0.015), (hx, F - 0.02, z), "LockerMetal")
    door.box((0.12, 0.004, 0.05), (mid_x, F - 0.002, Z1 - 0.10), "LockerPlate")       # 編號牌
    return door


def unwrap(objs):
    """套用倒角後一起展 UV，兩個物件共用一張貼圖。"""
    view_layer = bpy.context.view_layer
    for o in objs:
        view_layer.objects.active = o
        bpy.ops.object.modifier_apply(modifier="Bevel")
    for o in objs:
        o.select_set(True)
    view_layer.objects.active = objs[0]
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=0.004)
    bpy.ops.object.mode_set(mode="OBJECT")


def rust_shader(mat):
    """外漆＋鏽斑的程序紋理（只拿來烘焙）。鏽集中在：靠地面、凹縫、邊角，再加一點往下流的髒污。"""
    nt = mat.node_tree
    n, link = nt.nodes, nt.links
    bsdf = next(x for x in n if x.type == "BSDF_PRINCIPLED")

    def node(kind, **inputs):
        x = n.new(kind)
        for k, v in inputs.items():
            x.inputs[k].default_value = v
        return x

    def add(a, b):
        m = node("ShaderNodeMath")
        m.operation = "ADD"
        link.new(a, m.inputs[0])
        link.new(b, m.inputs[1])
        return m.outputs[0]

    def remap(src, a, b, c, d):
        m = node("ShaderNodeMapRange", **{"From Min": a, "From Max": b, "To Min": c, "To Max": d})
        m.clamp = True
        link.new(src, m.inputs["Value"])
        return m.outputs["Result"]

    def ramp(src, stops):
        r = n.new("ShaderNodeValToRGB")
        els = r.color_ramp.elements
        while len(els) < len(stops):
            els.new(0.5)
        for e, (pos, rgb) in zip(els, stops):
            e.position = pos
            e.color = (*rgb, 1.0)
        link.new(src, r.inputs["Fac"])
        return r.outputs["Color"]

    geo = n.new("ShaderNodeNewGeometry")                     # 世界座標：門和櫃身的鏽連得起來
    patches = node("ShaderNodeTexNoise", Scale=3.5, Detail=10.0, Roughness=0.65)
    link.new(geo.outputs["Position"], patches.inputs["Vector"])
    xyz = n.new("ShaderNodeSeparateXYZ")
    link.new(geo.outputs["Position"], xyz.inputs[0])
    floor = remap(xyz.outputs["Z"], 0.0, 0.6, 0.14, 0.0)        # 靠地面
    ao = node("ShaderNodeAmbientOcclusion", Distance=0.04)
    ao.only_local = True
    crevice = remap(ao.outputs["AO"], 0.55, 1.0, 0.12, 0.0)    # 凹縫、百葉片之間
    bevel = node("ShaderNodeBevel", Radius=0.006)
    dot = n.new("ShaderNodeVectorMath")
    dot.operation = "DOT_PRODUCT"
    link.new(bevel.outputs["Normal"], dot.inputs[0])
    link.new(geo.outputs["Normal"], dot.inputs[1])
    edge = remap(dot.outputs["Value"], 1.0, 0.85, 0.0, 0.07)   # 邊角掉漆
    amount = add(add(add(patches.outputs["Fac"], floor), crevice), edge)

    t = RUST_THRESHOLD
    paint = COLORS["LockerPaint"][0]
    color = ramp(amount, [
        (0.0, paint),
        (t - 0.06, paint),
        (t - 0.01, (0.23, 0.23, 0.17)),       # 鏽斑外圈的污漬
        (t + 0.02, (0.34, 0.13, 0.045)),      # 鏽
        (t + 0.16, (0.13, 0.05, 0.02)),       # 深鏽
    ])

    streak_uv = n.new("ShaderNodeMapping")                   # 拉長成直條：往下流的髒污
    streak_uv.inputs["Scale"].default_value = (30.0, 30.0, 1.5)
    link.new(geo.outputs["Position"], streak_uv.inputs["Vector"])
    streak = node("ShaderNodeTexNoise", Scale=1.0, Detail=4.0)
    link.new(streak_uv.outputs["Vector"], streak.inputs["Vector"])
    dirt = remap(streak.outputs["Fac"], 0.55, 0.8, 1.0, 0.88)
    final = n.new("ShaderNodeVectorMath")
    final.operation = "SCALE"
    link.new(color, final.inputs[0])
    link.new(dirt, final.inputs["Scale"])
    link.new(final.outputs["Vector"], bsdf.inputs["Base Color"])


def bake_paint(objs, mats):
    """把 LockerPaint 的程序紋理烘成貼圖，再把材質換成貼圖。"""
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.device = "CPU"
    scene.cycles.samples = 8
    rust_shader(mats["LockerPaint"])
    img = bpy.data.images.new("Locker_Paint", TEX_SIZE, TEX_SIZE)
    for mat in mats.values():                                # 每個材質都要有作用中的貼圖節點才能烘
        tex = mat.node_tree.nodes.new("ShaderNodeTexImage")
        tex.image = img
        mat.node_tree.nodes.active = tex
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.bake(type="DIFFUSE", pass_filter={"COLOR"}, margin=8, use_clear=True)
    os.makedirs(os.path.dirname(TEX_PATH), exist_ok=True)
    img.filepath_raw = TEX_PATH
    img.file_format = "PNG"
    img.save()

    for name, mat in mats.items():                           # 換回乾淨的材質；只有外漆接貼圖
        nt = mat.node_tree
        nt.nodes.clear()
        rgb, metallic, roughness = COLORS[name]
        bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
        bsdf.inputs["Base Color"].default_value = (*rgb, 1.0)
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
        out = nt.nodes.new("ShaderNodeOutputMaterial")
        nt.links.new(bsdf.outputs["BSDF"], out.inputs["Surface"])
        if name == "LockerPaint":
            tex = nt.nodes.new("ShaderNodeTexImage")
            tex.image = img
            nt.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])


def render_preview(path, cam_loc, target, door_obj, door_open_deg):
    scene = bpy.context.scene
    door_obj.rotation_euler = (0.0, 0.0, math.radians(-door_open_deg))  # 負值 = 往正面外開
    cam = scene.camera
    cam.location = Vector(cam_loc)
    cam.rotation_euler = (Vector(target) - Vector(cam_loc)).to_track_quat("-Z", "Y").to_euler()
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    door_obj.rotation_euler = (0.0, 0.0, 0.0)


def main():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    mats = {name: make_material(name, *spec) for name, spec in COLORS.items()}

    body = build_body().build(mats)
    door = build_door().build(mats)
    unwrap([body, door])
    bake_paint([body, door], mats)

    bpy.ops.wm.save_as_mainfile(filepath=BLEND_PATH)

    os.makedirs(os.path.dirname(FBX_PATH), exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=FBX_PATH,
        object_types={"MESH"},
        use_mesh_modifiers=True,
        apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",
        axis_up="Y",
        bake_space_transform=True,
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
        bake_anim=False,
        path_mode="RELATIVE",
    )

    # 預覽：Workbench 不用打光，看材質顏色和形狀
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.display.shading.color_type = "TEXTURE"
    scene.display.shading.light = "STUDIO"
    scene.display.shading.show_cavity = True
    scene.render.resolution_x, scene.render.resolution_y = 900, 1000
    cam_data = bpy.data.cameras.new("PreviewCam")
    cam_data.lens = 35
    cam = bpy.data.objects.new("PreviewCam", cam_data)
    scene.collection.objects.link(cam)
    scene.camera = cam
    render_preview(os.path.join(PREVIEW_DIR, "locker_closed.png"), (1.7, -2.6, 1.6), (0, 0, 1.0), door, 0)
    render_preview(os.path.join(PREVIEW_DIR, "locker_open.png"), (1.2, -2.8, 1.5), (0, 0, 1.0), door, 100)
    render_preview(os.path.join(PREVIEW_DIR, "locker_rust.png"), (0.5, -1.1, 0.5), (0, 0, 0.35), door, 0)
    cam_data.lens = 18
    render_preview(os.path.join(PREVIEW_DIR, "locker_inside.png"), (0, 0.05, 1.6), (0, -2, 1.55), door, 0)
    print("LOCKER BUILD OK", FBX_PATH)


main()
