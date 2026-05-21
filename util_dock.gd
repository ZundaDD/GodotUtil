@tool
extends EditorPlugin

var dock

func _enter_tree() -> void:
	var dock_scene = preload("res://addons/godotutil/util_dock.tscn").instantiate()
	
	dock = EditorDock.new()
	dock.add_child(dock_scene)

	dock.title = "😀控制面板"

	dock.default_slot = EditorDock.DOCK_SLOT_LEFT_BR
	dock.available_layouts = EditorDock.DOCK_LAYOUT_VERTICAL

	add_dock(dock)

func _exit_tree():
	remove_dock(dock)
	dock.queue_free()
