class_name RemapButton extends Button

@onready var controls_manager = ControlsManager
@onready var stringControlProperty : String
var bIsSet : bool = false

func _init():
	toggle_mode = true
	theme_type_variation = "RemapButton"
	
func _ready():
	set_process_unhandled_input(false)
	
func _process(delta: float):
	if stringControlProperty != null && !bIsSet:
		bIsSet = true
		update_key()
	
func _toggled(button_pressed):
	set_process_unhandled_input(button_pressed)
	if button_pressed:
		text = "... Awaiting Input ..."
		release_focus()
	else:
		update_key()
		controls_manager.save_config()
		grab_focus()
		
func _input(event: InputEvent) -> void:
	if event.is_action_pressed("ui_cancel"):
		button_pressed = false
		
	if event.is_action_type() and button_pressed:
		
		if IsKeyboardInput(event):
			RemoveActionKeyboard(stringControlProperty)
		
		if IsJoypadInput(event):
			RemoveActionJoypad(stringControlProperty)
			
		InputMap.action_add_event(stringControlProperty, event)
		button_pressed = false
	
	
func update_key():
	text = "%s" % InputMap.action_get_events(stringControlProperty)[0].as_text()
	
func IsKeyboardInput(event: InputEvent) -> bool:
	return (event is InputEventKey or event is InputEventMouse)

func ActionHasKeyboard(input : String) -> bool:
	var arrayInputEvent : Array[InputEvent] = InputMap.action_get_events(input)
	
	for inputEvent in arrayInputEvent:
		if IsKeyboardInput(inputEvent):
			return true
			
	return false

func RemoveActionKeyboard(input : String) -> void:
	var arrayInputEvent : Array[InputEvent] = InputMap.action_get_events(input)
	
	for inputEvent in arrayInputEvent:
		if IsKeyboardInput(inputEvent):
			InputMap.action_erase_event(input, inputEvent)

func IsJoypadInput(event: InputEvent) -> bool:
	return (event is InputEventJoypadButton or event is InputEventJoypadMotion)

func ActionHasJoypad(input : String) -> bool:
	var arrayInputEvent : Array[InputEvent] = InputMap.action_get_events(input)
	
	for inputEvent in arrayInputEvent:
		if IsJoypadInput(inputEvent):
			return true
			
	return false

func RemoveActionJoypad(input : String) -> void:
	var arrayInputEvent : Array[InputEvent] = InputMap.action_get_events(input)
	
	for inputEvent in arrayInputEvent:
		if IsJoypadInput(inputEvent):
			InputMap.action_erase_event(input, inputEvent)
