class_name ReMappableControlsCategory extends Control

var buttonPrefab = preload("../ReMappableControlsPrefabs/ReMappableControlsButton.tscn")

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	pass


func set_category(stringName : String, arrayInput : Array, boolVertical := false) -> void:
	name = stringName
	$CategoryGridContainer/CategoryNameLabel.text = stringName
	$CategoryGridContainer/CategoryNameLabel.add_theme_font_size_override("normal", 56)
	
	for stringInput in arrayInput:
		var newLabel := Label.new()
		#newLabel.name = stringInput
		#newLabel.text = stringInput
		#newLabel.add_theme_font_size_override("normal", 56)
		var button := buttonPrefab.instantiate()
		button.stringAction = stringInput
		button.stringCategory = stringName
		$CategoryGridContainer/InputsGridContainer.add_child(button)
