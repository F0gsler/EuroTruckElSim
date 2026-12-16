extends MenuKitMainMenu

@export var background_image: Texture2D

func _create_background() -> Control:
	if background_image == null:
		return super()

	var image := TextureRect.new()
	image.texture = background_image
	image.expand_mode = TextureRect.EXPAND_IGNORE_SIZE
	image.stretch_mode = TextureRect.STRETCH_KEEP_ASPECT_COVERED
	image.mouse_filter = Control.MOUSE_FILTER_IGNORE
	image.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	return image
