
// =====================================
// 1. BOOTSTRAP MODAL
// =====================================

const ticketModalElement = document.querySelector('#ticketModal');

const ticketModal = new bootstrap.Modal(ticketModalElement);

const buyButtons = document.querySelectorAll('.js-buy-ticket');


// =====================================
// 2. OPEN TICKET MODAL
// =====================================

buyButtons.forEach(function (button) {

    button.addEventListener('click', function () {

        ticketModal.show();

    });

});


// =====================================
// 3. FOCUS INPUT WHEN MODAL OPENS
// =====================================

ticketModalElement.addEventListener('shown.bs.modal', function () {

    document.querySelector('#quantity').focus();

});


// =====================================
// 4. SUBMIT TICKET FORM
// =====================================

const ticketForm = document.querySelector('#ticket-form');

ticketForm.addEventListener('submit', function (event) {

    event.preventDefault();

    if (!ticketForm.checkValidity()) {

        ticketForm.reportValidity();

        return;

    }

    alert('Your ticket form has been submitted!');

    ticketForm.reset();

    ticketModal.hide();

});


// =====================================
// 5. CONTACT FORM
// =====================================

const contactForm = document.querySelector('#contact-form');

contactForm.addEventListener('submit', function (event) {

    event.preventDefault();

    if (!contactForm.checkValidity()) {

        contactForm.reportValidity();

        return;

    }

    alert('Thank you for contacting us!');

    contactForm.reset();

});


// =====================================
// 6. CLOSE MOBILE NAVBAR AFTER CLICK
// =====================================

const navbarCollapse = document.querySelector('#mainNavbar');

const navLinks = document.querySelectorAll(
    '#mainNavbar .nav-link:not(.dropdown-toggle)'
);

navLinks.forEach(function (link) {

    link.addEventListener('click', function () {

        if (window.innerWidth < 768) {

            const bsCollapse = bootstrap.Collapse.getInstance(
                navbarCollapse
            );

            if (bsCollapse) {

                bsCollapse.hide();

            }

        }

    });

});
