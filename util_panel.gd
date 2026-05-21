@tool
extends Control

@export var resource: UtilResource

@export var btn_this: Button
@export var btn_config: Button
@export var btn_prefab: Button
@export var btn_sprite: Button
@export var btn_script: Button
@export var btn_zindex: Button
@export var btn_scanconfig: Button

func _ready():
	btn_this.pressed.connect(goto.bind("res://addons/godotutil"))
	btn_config.pressed.connect(goto.bind(resource.config_path))
	btn_prefab.pressed.connect(goto.bind(resource.prefab_path))
	btn_sprite.pressed.connect(goto.bind(resource.sprite_path))
	btn_script.pressed.connect(goto.bind(resource.script_path))
	btn_zindex.pressed.connect(scan_zindex)
	btn_scanconfig.pressed.connect(bash.bind("res://Assets/Config/ConfigCheck.gd"))
	
func goto(path: String):
	var fs_dock = EditorInterface.get_file_system_dock()
	fs_dock.navigate_to_path(path)

func bash(script_path: String):
	var script = load(script_path)
	
	if script and script is GDScript:
		var instance = script.new()
		
		if instance is EditorScript:
			instance._run()
		else:
			printerr("⚠️ 脚本%s不是 EditorScript！" % script_path)
		
func scan_zindex():
	print("=================================")
	var root = EditorInterface.get_edited_scene_root()
	if not root:
		return
	scanzindex(root, 0, 0)
	
func scanzindex(node: Node, parent_absolute_z: int,indent: int):
	var current_abs_z = parent_absolute_z

	if node is CanvasItem:
		if node.z_as_relative:
			current_abs_z += node.z_index
		else:
			current_abs_z = node.z_index

	if node is Control:
		print_rich("%s[color=yellow]%s[/color][color=cyan](%d : %d)[/color]" % ["  ".repeat(indent), node.name, current_abs_z, node.z_index])
		
	for child in node.get_children():
		scanzindex(child, current_abs_z, indent + 1)
