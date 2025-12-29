// Shuffle function to randomize door numbers
function shuffle(array) {
    const shuffled = [...array];
    for (let i = shuffled.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [shuffled[i], shuffled[j]] = [shuffled[j], shuffled[i]];
    }
    return shuffled;
}

// Create the advent calendar
function createCalendar() {
    const calendarElement = document.getElementById('calendar');

    // Create array of numbers 1-24
    const numbers = Array.from({ length: 24 }, (_, i) => i + 1);

    // Shuffle the numbers
    const shuffledNumbers = shuffle(numbers);

    // Create 24 doors
    for (let i = 1; i <= 24; i++) {
        const doorContainer = document.createElement('div');
        doorContainer.className = 'door-container';
        doorContainer.setAttribute('data-door', i);

        const door = document.createElement('div');
        door.className = 'door';

        // Front of the door (shows door number)
        const doorFront = document.createElement('div');
        doorFront.className = 'door-front';
        doorFront.textContent = i;

        // Back of the door (shows hidden content)
        const doorBack = document.createElement('div');
        doorBack.className = 'door-back';

        const number = document.createElement('div');
        number.className = 'number';
        number.textContent = shuffledNumbers[i - 1];
        doorBack.appendChild(number);

        // Special handling for door 24 - add download link
        if (i === 24) {
            const downloadLink = document.createElement('a');
            downloadLink.href = 'installer/HelloWorld.exe';
            downloadLink.download = 'HelloWorld.exe';
            downloadLink.className = 'download-link';
            downloadLink.textContent = '🎁 Download Your Gift!';
            downloadLink.onclick = function(e) {
                e.stopPropagation();
            };
            doorBack.appendChild(downloadLink);
        }

        door.appendChild(doorFront);
        door.appendChild(doorBack);
        doorContainer.appendChild(door);
        calendarElement.appendChild(doorContainer);
    }
}

// Initialize calendar when page loads
document.addEventListener('DOMContentLoaded', createCalendar);
