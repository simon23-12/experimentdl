# Advent Calendar 2024

An interactive Christmas advent calendar web application with 24 animated doors. Each door reveals a number, and door 24 contains a special surprise - a downloadable Windows program!

## Features

- 24 interactive doors with smooth hover animations
- Playful Christmas-themed design
- Randomized numbers behind doors (1-24)
- Door 24 contains a downloadable Windows installer
- Fully responsive design
- Deployed via GitHub Pages

## Live Demo

Visit the live site at: https://simon23-12.github.io/experimentdl/

## Project Structure

```
experimentdl/
├── index.html          # Main HTML structure
├── styles.css          # Christmas-themed styling and animations
├── script.js           # Door interaction logic
├── installer/          # Windows program source
│   ├── HelloWorld.exe  # Compiled Windows program
│   └── src/            # Source code for the program
├── .gitattributes      # Git LFS configuration for binary files
└── README.md           # This file
```

## How It Works

### Web Application
- Built with vanilla HTML, CSS, and JavaScript
- Each door is a clickable/hoverable element
- CSS transforms create the door-opening animation
- Numbers 1-24 are randomly shuffled behind doors
- Door 24 triggers a file download

### Windows Program
The downloadable program behind door 24:
1. Opens a window prompting "Press B"
2. When user presses the 'B' key, displays "Hello World" in a new window
3. Simple, lightweight Windows executable

## Local Development

1. Clone the repository:
```bash
git clone https://github.com/simon23-12/experimentdl.git
cd experimentdl
```

2. Open `index.html` in your browser:
```bash
# On Windows
start index.html

# Or simply double-click index.html
```

3. For the Windows program, navigate to `installer/` directory

## Deployment

This project is automatically deployed to GitHub Pages from the `main` branch.

To deploy updates:
```bash
git add .
git commit -m "Your update message"
git push origin main
```

GitHub Pages will automatically rebuild and deploy within a few minutes.

## Technologies Used

- **Frontend**: HTML5, CSS3, JavaScript (ES6+)
- **Deployment**: GitHub Pages
- **Windows Program**: Built with C# / .NET

## Browser Compatibility

- Chrome (latest)
- Firefox (latest)
- Edge (latest)
- Safari (latest)

## License

MIT License - Feel free to use this project for learning and experimentation.

## Author

Created as an experimental project to explore web deployment and interactive animations.

---

Merry Christmas! 🎄
