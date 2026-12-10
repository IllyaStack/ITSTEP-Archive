import keyboard

def remove_if_match(event):
    global text
    if text and event.name == text[0].lower():
        text = text[1:]
        print(text)

work = True
text = input("Tape(or just paste) text witch you`d like to practice\n\t")

work = True
while work:
    keyboard.on_press(remove_if_match)
    try:
        while True:
            event = keyboard.read_event()  # Чекає на натискання будь-якої клавіші
            if event.event_type == keyboard.KEY_DOWN:  # Якщо клавішу натиснуто
                remove_if_match(event)
            if event.name == "esc":  # Вихід з програми
                break
    except KeyboardInterrupt:
        print("\nПрограму перервано вручну.")