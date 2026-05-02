extends Node

var arrayInputStringName := InputMap.get_actions().filter(is_re_mappable_controls)

func _ready() -> void:
	load_config()

func is_re_mappable_controls(stringName : StringName):
	return stringName.contains("ReMappableControls")

func load_config():
	var configFile = ConfigFile.new()
	var err = configFile.load("user://controls.cfg")
	#if config doesn't exist, create config
	if err != OK:
		create_config(configFile)
	
	for stringName : String in arrayInputStringName :
		var stringSplit := stringName.split("_")
		var stringCategory := stringSplit[1]
		var stringInput := stringSplit[2]
		
		#load config values
		InputMap.action_erase_events(stringName)
		
		var a_Input : Array[InputEvent] = configFile.get_value(stringCategory, stringInput)
		
		for input_event in a_Input :
			InputMap.action_add_event(stringName, input_event)
		
func create_config(config:ConfigFile):
	#create default values
	for stringName : String in arrayInputStringName :
		var stringSplit := stringName.split("_")
		var stringCategory := stringSplit[1]
		var stringInput := stringSplit[2]
	
		config.set_value(stringCategory, stringInput, InputMap.action_get_events(stringName))
		
	#save config
	config.save("user://controls.cfg")

func save_config():
	var config = ConfigFile.new()
	
	for stringName : String in arrayInputStringName :
		var stringSplit := stringName.split("_")
		var stringCategory := stringSplit[1]
		var stringInput := stringSplit[2]
	
		config.set_value(stringCategory, stringInput, InputMap.action_get_events(stringName))
	
	#save config
	config.save("user://controls.cfg")
