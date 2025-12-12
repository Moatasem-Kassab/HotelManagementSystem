let bookings = JSON.parse(localStorage.getItem("bookings")) || [];
let rooms = JSON.parse(localStorage.getItem("rooms")) || [];
let guests = JSON.parse(localStorage.getItem("guests")) || [];

function saveBookings() {
    localStorage.setItem("bookings", JSON.stringify(bookings));
    updateRoomAvailability();
}

function loadDropdowns() {
    let guestSelect = document.getElementById("bookingGuest");
    let roomSelect = document.getElementById("bookingRoom");

    guestSelect.innerHTML = `<option value="">Select Guest</option>`;
    roomSelect.innerHTML = `<option value="" disabled selected hidden>Select Room</option>`;

    guests.forEach(g => {
        guestSelect.innerHTML += `<option value="${g.id}">${g.name}</option>`;
    });

    rooms.forEach(r => {
        roomSelect.innerHTML += `<option value="${r.id}">Room ${r.number} (${r.type})</option>`;
    });
}

function isRoomAvailable(roomId, checkIn, checkOut) {
    return !bookings.some(b => {
        if (b.roomId !== roomId || b.status !== "Confirmed") return false;

        return (
            (checkIn >= b.checkIn && checkIn < b.checkOut) ||
            (checkOut > b.checkIn && checkOut <= b.checkOut) ||
            (checkIn <= b.checkIn && checkOut >= b.checkOut)
        );
    });
}

function addBooking() {
    let guestId = Number(document.getElementById("bookingGuest").value);
    let roomId = Number(document.getElementById("bookingRoom").value);
    let checkIn = document.getElementById("checkInDate").value;
    let checkOut = document.getElementById("checkOutDate").value;

    if (!guestId || !roomId || !checkIn || !checkOut) {
        alert("Please fill all fields");
        return;
    }

    if (checkOut <= checkIn) {
        alert("Check-out must be after check-in.");
        return;
    }

    if (!isRoomAvailable(roomId, checkIn, checkOut)) {
        alert("❌ The selected room is already booked for those dates.");
        return;
    }

    bookings.push({
        id: Date.now(),
        guestId,
        roomId,
        checkIn,
        checkOut,
        status: "Confirmed"
    });

    saveBookings();
    displayBookings();
    loadDropdowns();

    document.getElementById("bookingGuest").value = "";
    document.getElementById("bookingRoom").value = "";
    document.getElementById("checkInDate").value = "";
    document.getElementById("checkOutDate").value = "";
}

function deleteBooking(id) {
    bookings = bookings.filter(b => b.id !== id);
    saveBookings();
    displayBookings();
    loadDropdowns();
}

function toggleStatus(id) {
    bookings = bookings.map(b => {
        if (b.id === id) {
            b.status = b.status === "Confirmed" ? "Cancelled" : "Confirmed";
        }
        return b;
    });

    saveBookings();
    displayBookings();
}

function displayBookings() {
    let table = document.getElementById("bookingTable");
    table.innerHTML = "";

    bookings.forEach(b => {
        let guest = guests.find(g => g.id === b.guestId);
        let room = rooms.find(r => r.id === b.roomId);

        table.innerHTML += `
            <tr>
                <td>${guest ? guest.name : "Deleted Guest"}</td>
                <td>${room ? "Room " + room.number : "Deleted Room"}</td>
                <td>${b.checkIn}</td>
                <td>${b.checkOut}</td>
                <td>
                    <span class="badge bg-${b.status === "Confirmed" ? "success" : "danger"}">
                        ${b.status}
                    </span>
                </td>
                <td>
                    <button class="btn btn-warning btn-sm" onclick="toggleStatus(${b.id})">Toggle Status</button>
                    <button class="btn btn-danger btn-sm" onclick="deleteBooking(${b.id})">Delete</button>
                </td>
            </tr>
        `;
    });
}

function updateRoomAvailability() {
    let today = new Date().toISOString().split("T")[0];

    rooms = rooms.map(room => {
        const hasFutureBooking = bookings.some(b =>
            b.roomId === room.id &&
            b.status === "Confirmed" &&
            b.checkOut > today
        );

        return {
            ...room,
            availability: hasFutureBooking ? "Occupied" : "Available"
        };
    });

    localStorage.setItem("rooms", JSON.stringify(rooms));
}

window.onload = function() {
    loadDropdowns();
    displayBookings();
};
