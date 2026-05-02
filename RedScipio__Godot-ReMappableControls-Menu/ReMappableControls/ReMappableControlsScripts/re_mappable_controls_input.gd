class_name ReMappableControlsInput extends Control

@export var stringAction: String
@export var stringCategory: String

func _ready():
	$GridContainer/ReMappableControlsButton.stringControlProperty = "_".join(["ReMappableControls", stringCategory, stringAction])
	$GridContainer/InputNameLabel.text = stringAction.to_pascal_case() + " : "
