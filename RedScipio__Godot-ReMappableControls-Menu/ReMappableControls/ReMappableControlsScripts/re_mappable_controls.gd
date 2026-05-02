class_name ReMappableControls extends Control

#region Not used in this version of "ReMappableControls"
@export var bIsMultiplayer : bool = false
@export var bIsDoubleControls : bool = false
@export var bIsCrossControls : bool = false
#endregion

var categoryPrefab = preload("../ReMappableControlsPrefabs/ReMappableControlsCategory.tscn")

func is_re_mappable_controls(stringName : StringName):
	return stringName.contains("ReMappableControls")

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	#region Extract "ReMappableControls" categories and inputs names from the InputMap
	var arrayInputStringName := InputMap.get_actions().filter(is_re_mappable_controls)
	var dictionnaryInputCategories = {}
	
	for stringName : String in arrayInputStringName :
		var stringSplit := stringName.split("_")
		var stringCategory := stringSplit[1]
		var stringInput := stringSplit[2]
		
		if dictionnaryInputCategories.has(stringCategory) :
			dictionnaryInputCategories[stringCategory].append(stringInput)
		else :
			dictionnaryInputCategories[stringCategory] = [stringInput]
	#endregion
	
	#region Generate "ReMappableControls" categories and inputs structure
	for stringInputCategory in dictionnaryInputCategories :
		var category := categoryPrefab.instantiate()
		category.set_category(stringInputCategory, dictionnaryInputCategories[stringInputCategory], true)
		$CategoriesGridContainer.add_child(category)
	#endregion

# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	pass


func _on_button_pressed() -> void:
	get_tree().change_scene_to_file("res://Scènes/MainMenu.tscn")
