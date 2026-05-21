extends Resource
class_name UtilResource

@export_category("快捷路径配置")
## 预制件路径
@export_dir var prefab_path: String = "res://"
@export_dir var sprite_path: String = "res://"
@export_dir var config_path: String = "res://"
@export_dir var script_path: String = "res://"

func _init(prefab ="res://Assets/Config",  sprite= "res://Assets/Sprites", config = "res://Assets/Config"):
	prefab_path = prefab
	sprite_path = sprite
	config_path = config
