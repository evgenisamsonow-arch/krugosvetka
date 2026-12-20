import bpy


def start():
    scene = bpy.context.scene
    camera = bpy.data.objects.get("Камера катсцены")
    if camera:
        scene.camera = camera
    scene.frame_set(120)
    bpy.ops.screen.animation_play()
    return None


bpy.app.timers.register(start, first_interval=0.6)
