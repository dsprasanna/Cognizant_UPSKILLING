console.log("Welcome to the Community Portal");


// Show alert when page is loaded

window.onload = function () {

    alert("Welcome to the Community Portal");

};


// ==========================================
// Event Class
// ==========================================

class Event {

    constructor(name, date, category, location, seats) {

        this.name = name;
        this.date = date;
        this.category = category;
        this.location = location;
        this.seats = seats;

    }

}


// Prototype method

Event.prototype.checkAvailability = function () {

    return this.seats > 0;

};


// ==========================================
// Event List
// ==========================================

let events = [

    new Event(
        "Music Festival",
        "2026-09-20",
        "Music",
        "City Park",
        50
    ),

    new Event(
        "Baking Workshop",
        "2026-09-25",
        "Workshop",
        "Community Hall",
        20
    ),

    new Event(
        "Football Match",
        "2026-09-30",
        "Sports",
        "Sports Ground",
        30
    ),

    new Event(
        "Local Music Night",
        "2026-10-05",
        "Music",
        "Town Hall",
        40
    )

];


// ==========================================
// Variables
// ==========================================

const eventName = "Music Festival";

const eventDate = "2026-09-20";

let availableSeats = 50;


// Template literal

console.log(
    `Event: ${eventName}, Date: ${eventDate}, Seats: ${availableSeats}`
);


// ==========================================
// Add Event
// ==========================================

function addEvent(
    name,
    date,
    category = "General",
    location = "Community Hall",
    seats = 10
) {

    let newEvent = new Event(
        name,
        date,
        category,
        location,
        seats
    );

    events.push(newEvent);

    displayEvents();

}


// ==========================================
// Register User
// ==========================================

function registerUser(index) {

    try {

        if (index < 0 || index >= events.length) {

            throw new Error("Event not found");

        }


        let selectedEvent = events[index];


        if (!selectedEvent.checkAvailability()) {

            throw new Error("No seats available");

        }


        selectedEvent.seats--;

        availableSeats--;

        console.log(
            "Registration successful"
        );


        displayEvents();

        $("#formMessage").text(
            "Registration successful."
        );


    }
    catch (error) {

        console.log(error.message);

        $("#formError").text(
            error.message
        );

    }

}


// ==========================================
// Filter Events By Category
// ==========================================

function filterEventsByCategory(category, callback) {

    let filteredEvents;


    if (category === "all") {

        filteredEvents = events;

    }
    else {

        filteredEvents =
            events.filter(function (event) {

                return event.category === category;

            });

    }


    if (callback) {

        callback(filteredEvents);

    }


    return filteredEvents;

}


// ==========================================
// Closure
// ==========================================

function registrationCounter() {

    let totalRegistrations = 0;


    return function () {

        totalRegistrations++;

        return totalRegistrations;

    };

}


const countRegistrations =
    registrationCounter();


// ==========================================
// Display Events
// ==========================================

function displayEvents(eventArray = events) {

    const eventList =
        document.querySelector("#eventList");

    eventList.innerHTML = "";


    eventArray.forEach(function (event, index) {

        // Hide past/full events

        let today =
            new Date();

        let eventDate =
            new Date(event.date);


        if (
            eventDate < today ||
            event.seats <= 0
        ) {

            return;

        }


        let card =
            document.createElement("div");


        card.className =
            "eventCard";


        card.innerHTML = `

            <h3>${event.name}</h3>

            <p>Date: ${event.date}</p>

            <p>Category: ${event.category}</p>

            <p>Location: ${event.location}</p>

            <p>Available Seats: ${event.seats}</p>

            <button onclick="registerUser(${events.indexOf(event)})">
                Register
            </button>

            <button onclick="cancelRegistration(${events.indexOf(event)})">
                Cancel
            </button>

        `;


        eventList.appendChild(card);

    });


    updateEventSelect(eventArray);

}


// ==========================================
// Filter Events
// ==========================================

function filterEvents() {

    let category =
        document.querySelector("#category").value;


    filterEventsByCategory(
        category,
        function (filteredEvents) {

            displayEvents(filteredEvents);

        }
    );

}


// ==========================================
// Search Event
// ==========================================

function searchEvent(event) {

    if (event.key === "Enter") {

        let searchText =
            document.querySelector("#search")
                .value
                .toLowerCase();


        let result =
            events.filter(function (item) {

                return item.name
                    .toLowerCase()
                    .includes(searchText);

            });


        displayEvents(result);

    }

}


// ==========================================
// Cancel Registration
// ==========================================

function cancelRegistration(index) {

    events[index].seats++;

    displayEvents();

    $("#formMessage").text(
        "Registration cancelled."
    );

}


// ==========================================
// Update Event Select
// ==========================================

function updateEventSelect(eventArray) {

    let select =
        document.querySelector("#eventSelect");


    select.innerHTML =
        '<option value="">Select Event</option>';


    eventArray.forEach(function (event) {

        let option =
            document.createElement("option");

        option.value =
            event.name;

        option.textContent =
            event.name;

        select.appendChild(option);

    });

}


// ==========================================
// Array filter()
// ==========================================

function showMusicEvents() {

    let musicEvents =
        events.filter(function (event) {

            return event.category === "Music";

        });

    console.log(musicEvents);

}


// ==========================================
// Array map()
// ==========================================

let displayNames =
    events.map(function (event) {

        return "Workshop on " + event.name;

    });

console.log(displayNames);


// ==========================================
// Object.entries()
// ==========================================

events.forEach(function (event) {

    console.log(
        Object.entries(event)
    );

});


// ==========================================
// Spread Operator
// ==========================================

let copiedEvents =
    [...events];

console.log(copiedEvents);


// ==========================================
// Form Handling
// ==========================================

document
    .querySelector("#registrationForm")
    .addEventListener("submit", function (event) {

        event.preventDefault();


        let form =
            event.target;


        let name =
            form.elements["name"].value;

        let email =
            form.elements["email"].value;

        let selectedEvent =
            form.elements["event"].value;


        let error =
            document.querySelector("#formError");


        error.textContent = "";


        // Validation

        if (name === "") {

            error.textContent =
                "Please enter your name.";

            return;

        }


        if (email === "") {

            error.textContent =
                "Please enter your email.";

            return;

        }


        if (selectedEvent === "") {

            error.textContent =
                "Please select an event.";

            return;

        }


        console.log("Form validation successful");

        console.log("Name:", name);

        console.log("Email:", email);

        console.log("Event:", selectedEvent);


        sendRegistration(
            name,
            email,
            selectedEvent
        );

    });


// ==========================================
// Fetch Events - .then() and .catch()
// ==========================================

function getEvents() {

    fetch(
        "https://jsonplaceholder.typicode.com/posts"
    )

        .then(function (response) {

            return response.json();

        })

        .then(function (data) {

            console.log(
                "Mock API data received:",
                data
            );

        })

        .catch(function (error) {

            console.log(
                "Error fetching events:",
                error
            );

        });

}


// ==========================================
// Async / Await
// ==========================================

async function getEventsAsync() {

    let loading =
        document.querySelector("#loading");


    loading.textContent =
        "Loading events...";


    try {

        let response =
            await fetch(
                "https://jsonplaceholder.typicode.com/posts"
            );


        let data =
            await response.json();


        console.log(
            "Events loaded using async/await:",
            data
        );


        loading.textContent =
            "Events loaded.";

    }
    catch (error) {

        loading.textContent =
            "Failed to load events.";

        console.log(error);

    }

}


// ==========================================
// POST Registration
// ==========================================

function sendRegistration(
    name,
    email,
    selectedEvent
) {

    let data = {

        name: name,
        email: email,
        event: selectedEvent

    };


    console.log(
        "Sending registration:",
        data
    );


    setTimeout(function () {

        fetch(
            "https://jsonplaceholder.typicode.com/posts",
            {
                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify(data)

            }
        )

            .then(function (response) {

                return response.json();

            })

            .then(function (result) {

                console.log(
                    "Registration response:",
                    result
                );


                document.querySelector(
                    "#formMessage"
                ).textContent =
                    "Registration successful.";


                countRegistrations();


                let registrations =
                    countRegistrations();

                console.log(
                    "Total registrations:",
                    registrations
                );

            })

            .catch(function (error) {

                document.querySelector(
                    "#formError"
                ).textContent =
                    "Registration failed.";

                console.log(error);

            });

    }, 1000);

}


// ==========================================
// jQuery
// ==========================================

$("#registerBtn").click(function () {

    console.log(
        "Register button clicked using jQuery"
    );

});


// Fade in event cards

$(".eventCard").fadeIn();


// Fade out example

function hideEventCards() {

    $(".eventCard").fadeOut();

}


// ==========================================
// Start Application
// ==========================================

displayEvents();

getEvents();

getEventsAsync();


// Example of adding an event

// addEvent(
//     "Drawing Workshop",
//     "2026-10-10",
//     "Workshop",
//     "Community Hall",
//     15
// );


// Framework benefit:
// React or Vue can make it easier to build
// and maintain dynamic user interfaces.