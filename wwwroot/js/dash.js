// Calendar and Event Management System
let currentDate = new Date();
let selectedDate = new Date();
let events = {
    // Sample events - in real app, this would come from your backend/database
    [`${new Date().getFullYear()}-${String(new Date().getMonth() + 1).padStart(2, '0')}-${String(new Date().getDate()).padStart(2, '0')}`]: [
        { time: '09:00', title: 'Patient Consultation', type: 'appointment', priority: 'high', location: 'Room 205' },
        { time: '11:30', title: 'Surgery Review Meeting', type: 'meeting', priority: 'medium', location: 'Conference Room A' },
        { time: '14:00', title: 'Emergency Department Rounds', type: 'rounds', priority: 'high', location: 'Emergency Ward' },
        { time: '16:30', title: 'Staff Meeting', type: 'meeting', priority: 'low', location: 'Admin Office' }
    ]
};

// Update date and time
function updateDateTime() {
    const now = new Date();
    const options = {
        weekday: 'long',
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    };
    document.getElementById('currentDateTime').textContent = now.toLocaleDateString('en-US', options);
}

// Generate calendar
function generateCalendar() {
    const calendar = document.getElementById('calendar');
    calendar.innerHTML = '';

    const year = currentDate.getFullYear();
    const month = currentDate.getMonth();

    // Update month/year display
    const monthNames = ['January', 'February', 'March', 'April', 'May', 'June',
        'July', 'August', 'September', 'October', 'November', 'December'];
    document.getElementById('monthYear').textContent = `${monthNames[month]} ${year}`;

    // Days of week header
    const daysOfWeek = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
    daysOfWeek.forEach(day => {
        const dayHeader = document.createElement('div');
        dayHeader.textContent = day;
        dayHeader.style.fontWeight = 'bold';
        dayHeader.style.color = '#8B0000';
        dayHeader.classList.add('cal-day');
        calendar.appendChild(dayHeader);
    });

    // Get first day of month and number of days
    const firstDay = new Date(year, month, 1).getDay();
    const daysInMonth = new Date(year, month + 1, 0).getDate();
    const daysInPrevMonth = new Date(year, month, 0).getDate();

    // Add days from previous month
    for (let i = firstDay - 1; i >= 0; i--) {
        const dayElement = document.createElement('div');
        dayElement.textContent = daysInPrevMonth - i;
        dayElement.classList.add('cal-day', 'other-month');
        calendar.appendChild(dayElement);
    }

    // Add days of current month
    const today = new Date();
    for (let day = 1; day <= daysInMonth; day++) {
        const dayElement = document.createElement('div');
        dayElement.textContent = day;
        dayElement.classList.add('cal-day');

        const dateKey = `${year}-${String(month + 1).padStart(2, '0')}-${String(day).padStart(2, '0')}`;

        // Check if it's today
        if (day === today.getDate() && month === today.getMonth() && year === today.getFullYear()) {
            dayElement.classList.add('today');
        }

        // Check if it's selected
        if (day === selectedDate.getDate() && month === selectedDate.getMonth() && year === selectedDate.getFullYear()) {
            dayElement.classList.add('selected');
        }

        // Check if it has events
        if (events[dateKey] && events[dateKey].length > 0) {
            dayElement.classList.add('has-event');
            const indicator = document.createElement('div');
            indicator.classList.add('event-indicator');
            dayElement.appendChild(indicator);
        }

        // Add click event
        dayElement.addEventListener('click', () => selectDate(year, month, day));

        calendar.appendChild(dayElement);
    }

    // Add days from next month
    const remainingCells = 42 - (firstDay + daysInMonth); // 6 rows × 7 days
    for (let day = 1; day <= remainingCells; day++) {
        const dayElement = document.createElement('div');
        dayElement.textContent = day;
        dayElement.classList.add('cal-day', 'other-month');
        calendar.appendChild(dayElement);
    }

    updateDailyInfo();
}

function changeMonth(direction) {
    currentDate.setMonth(currentDate.getMonth() + direction);
    generateCalendar();
}

function selectDate(year, month, day) {
    selectedDate = new Date(year, month, day);
    generateCalendar();
}

function updateDailyInfo() {
    const dateKey = `${selectedDate.getFullYear()}-${String(selectedDate.getMonth() + 1).padStart(2, '0')}-${String(selectedDate.getDate()).padStart(2, '0')}`;
    const dayEvents = events[dateKey] || [];

    const today = new Date();
    const isToday = selectedDate.toDateString() === today.toDateString();

    document.getElementById('selectedDateTitle').innerHTML = `
                ${isToday ? "Today's" : selectedDate.toLocaleDateString('en-US', { weekday: 'long', month: 'long', day: 'numeric' })} Activities
                <button class="add-event-btn" onclick="openAddEventModal()">+ Add Event</button>
            `;

    const eventList = document.getElementById('eventList');
    eventList.innerHTML = '';

    if (dayEvents.length === 0) {
        eventList.innerHTML = '<li class="event-item">No events scheduled for this date</li>';
    } else {
        dayEvents.sort((a, b) => a.time.localeCompare(b.time));
        dayEvents.forEach(event => {
            const eventItem = document.createElement('li');
            eventItem.classList.add('event-item');
            eventItem.innerHTML = `
                        <span class="event-time">${event.time}</span>
                        <span class="event-title">${event.title}${event.location ? ` (${event.location})` : ''}</span>
                        <span class="event-priority priority-${event.priority}">${event.priority.toUpperCase()}</span>
                    `;
            eventList.appendChild(eventItem);
        });
    }
}

function openAddEventModal() {
    const modal = document.getElementById('addEventModal');
    document.getElementById('eventDate').value = selectedDate.toISOString().split('T')[0];
    modal.classList.add('active');
}

function closeAddEventModal() {
    const modal = document.getElementById('addEventModal');
    modal.classList.remove('active');
    document.getElementById('eventForm').reset();
}

// Handle form submission
document.getElementById('eventForm').addEventListener('submit', function (e) {
    e.preventDefault();

    const title = document.getElementById('eventTitle').value;
    const date = document.getElementById('eventDate').value;
    const time = document.getElementById('eventTime').value;
    const type = document.getElementById('eventType').value;
    const priority = document.getElementById('eventPriority').value;
    const location = document.getElementById('eventLocation').value;
    const notes = document.getElementById('eventNotes').value;

    // Create new event object
    const newEvent = {
        time: time,
        title: title,
        type: type,
        priority: priority,
        location: location,
        notes: notes
    };

    // Add to events object
    if (!events[date]) {
        events[date] = [];
    }
    events[date].push(newEvent);

    // Update calendar and daily info
    generateCalendar();
    closeAddEventModal();

    // In a real application, you would also send this data to your backend
    console.log('New event added:', newEvent);
});

// Close modal when clicking outside
document.getElementById('addEventModal').addEventListener('click', function (e) {
    if (e.target === this) {
        closeAddEventModal();
    }
});

// Navigation functionality
document.querySelectorAll('.nav-item').forEach(item => {
    item.addEventListener('click', function () {
        document.querySelectorAll('.nav-item').forEach(nav => nav.classList.remove('active'));
        this.classList.add('active');
    });
});

// Card button interactions
document.querySelectorAll('.card-button').forEach(button => {
    button.addEventListener('click', function () {
        alert('Feature coming soon! This would navigate to: ' + this.textContent);
    });
});

// Auto-refresh events (simulate real-time updates)
setInterval(() => {
    // In a real application, this would fetch updated data from your backend
    updateDateTime();

    // Simulate receiving new urgent events
    const now = new Date();
    const todayKey = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`;

    // Randomly add urgent alerts (simulation)
    if (Math.random() < 0.1) { // 10% chance every minute
        if (!events[todayKey]) events[todayKey] = [];

        const urgentAlerts = [
            'Emergency Patient Arrival',
            'Code Blue - ICU',
            'Urgent Surgery Required',
            'Critical Lab Results'
        ];

        const randomAlert = urgentAlerts[Math.floor(Math.random() * urgentAlerts.length)];
        const currentTime = now.getHours().toString().padStart(2, '0') + ':' + now.getMinutes().toString().padStart(2, '0');

        events[todayKey].push({
            time: currentTime,
            title: randomAlert,
            type: 'emergency',
            priority: 'high',
            location: 'Various',
            notes: 'Auto-generated alert'
        });

        generateCalendar(); // Refresh calendar
    }
}, 60000); // Check every minute

// Initialize
updateDateTime();
generateCalendar();
setInterval(updateDateTime, 60000); // Update time every minute