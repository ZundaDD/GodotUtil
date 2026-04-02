@tool
extends Control

@export var resource: UtilResource

@export var btn_config: Button
@export var btn_prefab: Button
@export var btn_sprite: Button
@export var btn_script: Button

func _ready():
	btn_config.pressed.connect(goto.bind(resource.config_path))
	btn_prefab.pressed.connect(goto.bind(resource.prefab_path))
	btn_sprite.pressed.connect(goto.bind(resource.sprite_path))
	btn_script.pressed.connect(goto.bind(resource.script_path))
	
func goto(path: String):
	var fs_dock = EditorInterface.get_file_system_dock()
	fs_dock.navigate_to_path(path)
