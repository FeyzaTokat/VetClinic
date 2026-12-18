document.addEventListener('DOMContentLoaded', () => {

    const clinicSelect = document.getElementById('clinicSelect');
    const serviceSelect = document.getElementById('serviceSelect');
    const veterinarianSelect = document.getElementById('veterinarianSelect');
    const dateInput = document.getElementById('dateInput');
    const slotSelect = document.getElementById('slotSelect');

    if (!clinicSelect || !serviceSelect ||
        !veterinarianSelect || !dateInput || !slotSelect) {

        console.error('Randevu formu elemanları bulunamadı.');
        return;
    }

    const areaPrefix = window.location.pathname.toLowerCase().includes('/member/')
        ? '/Member'
        : '';

    async function loadVeterinarians() {

        const clinicId = clinicSelect.value;
        const serviceId = serviceSelect.value;

        veterinarianSelect.innerHTML =
            '<option value="">-- Veteriner Seçin --</option>';

        slotSelect.innerHTML =
            '<option value="">-- Önce veteriner seçin --</option>';

        if (!clinicId || !serviceId) {
            return;
        }

        veterinarianSelect.innerHTML =
            '<option value="">Yükleniyor...</option>';

        try {

            const params = new URLSearchParams({
                clinicId: clinicId,
                serviceId: serviceId
            });

            const response = await fetch(
                `${areaPrefix}/Appointment/GetVeterinarians?${params}`
            );

            if (!response.ok) {
                throw new Error(`HTTP hatası: ${response.status}`);
            }

            const data = await response.json();

            veterinarianSelect.innerHTML =
                '<option value="">-- Veteriner Seçin --</option>';

            if (!Array.isArray(data) || data.length === 0) {

                veterinarianSelect.innerHTML =
                    '<option value="">Uygun veteriner bulunamadı</option>';

                return;
            }

            data.forEach(vet => {

                const option = document.createElement('option');

                option.value = vet.id;
                option.textContent = vet.name;

                veterinarianSelect.appendChild(option);

            });

        }
        catch (error) {

            console.error('Veteriner yükleme hatası:', error);

            veterinarianSelect.innerHTML =
                '<option value="">Veterinerler yüklenemedi</option>';
        }
    }

    async function loadSlots() {

        const veterinarianId = veterinarianSelect.value;
        const serviceId = serviceSelect.value;
        const date = dateInput.value;

        slotSelect.innerHTML =
            '<option value="">-- Saat Seçin --</option>';

        if (!veterinarianId || !serviceId || !date) {
            return;
        }

        slotSelect.innerHTML =
            '<option value="">Yükleniyor...</option>';

        try {

            const params = new URLSearchParams({
                veterinarianId: veterinarianId,
                serviceId: serviceId,
                date: date
            });

            const response = await fetch(
                `${areaPrefix}/Appointment/GetAvailableSlots?${params}`
            );

            if (!response.ok) {
                throw new Error(`HTTP hatası: ${response.status}`);
            }

            const slots = await response.json();

            if (slots.error) {

                slotSelect.innerHTML = '';

                const option = document.createElement('option');
                option.value = '';
                option.textContent = slots.error;

                slotSelect.appendChild(option);
                return;
            }

            slotSelect.innerHTML =
                '<option value="">-- Saat Seçin --</option>';

            if (!Array.isArray(slots) || slots.length === 0) {

                slotSelect.innerHTML =
                    '<option value="">Bu tarihte uygun saat yok</option>';

                return;
            }

            slots.forEach(slot => {

                const option = document.createElement('option');

                option.value = `${date}T${slot}:00`;
                option.textContent = slot;

                slotSelect.appendChild(option);

            });

        }
        catch (error) {

            console.error('Saat yükleme hatası:', error);

            slotSelect.innerHTML =
                '<option value="">Saatler yüklenemedi</option>';
        }
    }

    clinicSelect.addEventListener('change', loadVeterinarians);
    serviceSelect.addEventListener('change', loadVeterinarians);
    veterinarianSelect.addEventListener('change', loadSlots);
    dateInput.addEventListener('change', loadSlots);

    if (clinicSelect.value && serviceSelect.value) {
        loadVeterinarians();
    }

});