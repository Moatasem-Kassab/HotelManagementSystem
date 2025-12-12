let guests = JSON.parse(localStorage.getItem("guests")) || [];
let updateId = null; // To store which guest is being updated

function saveGuests() {
  localStorage.setItem("guests", JSON.stringify(guests));
}

function addGuest() {
  // If we are updating, run saveUpdate instead
  if (updateId !== null) {
    saveUpdate();
    return;
  }

  let name = document.getElementById("guestName").value;
  let contactInfo = document.getElementById("contactInformation").value;

  if (!name || !contactInfo) {
    alert("Please fill all fields");
    return;
  } else if (!contactInfo.includes("@") || !contactInfo.includes(".")) {
    alert("Please write a valid email");
    return;
  }

  guests.push({
    id: Date.now(),
    name,
    contactInfo,
  });

  saveGuests();
  displayGuests();
  clearInputs();
}

function startUpdate(id) {
  const guest = guests.find(g => g.id === id);

  document.getElementById("guestName").value = guest.name;
  document.getElementById("contactInformation").value = guest.contactInfo;

  document.querySelector("button[onclick='addGuest()']").innerText = "Save Changes";

  updateId = id;
}

function saveUpdate() {
  let name = document.getElementById("guestName").value;
  let contactInfo = document.getElementById("contactInformation").value;

  if (!name || !contactInfo) {
    alert("Please fill all fields");
    return;
  } else if (!contactInfo.includes("@") || !contactInfo.includes(".")) {
    alert("Please write a valid email");
    return;
  }

  guests = guests.map(g =>
    g.id === updateId ? { ...g, name, contactInfo } : g
  );

  saveGuests();
  displayGuests();

  // Reset form
  clearInputs();
  updateId = null;

  // Return button to Add mode
  document.querySelector("button[onclick='addGuest()']").innerText = "Add";
}

function deleteGuest(id) {
  guests = guests.filter((guest) => guest.id !== id);
  saveGuests();
  displayGuests();
}

function clearInputs() {
  document.getElementById("guestName").value = "";
  document.getElementById("contactInformation").value = "";
}

function displayGuests() {
  let table = document.getElementById("guestTable");
  table.innerHTML = "";

  guests.forEach((guest) => {
    table.innerHTML += `
      <tr>
          <td>${guest.id}</td>
          <td>${guest.name}</td>
          <td>${guest.contactInfo}</td>
          <td>
              <button class="btn btn-warning btn-sm" onclick="startUpdate(${guest.id})">
                  Update
              </button>
              <button class="btn btn-danger btn-sm" onclick="deleteGuest(${guest.id})">
                  Delete
              </button>
          </td>
      </tr>
    `;
  });
}

displayGuests();
