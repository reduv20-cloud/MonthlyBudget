document.addEventListener('DOMContentLoaded', () => {
	const form = document.querySelector('[data-transaction-form]');
	if (!form) return;

	const typeRadios = form.querySelectorAll('input[name="Input.Type"]');
	const categoryField = form.querySelector('[data-category-field]');
	const categorySelect = categoryField.querySelector('select');
	const amuntInput = form.querySelector('[data-amount]');

	// Veniturile nu au nevoie de categorie: ascund campul si il golesc

	function updateCategoryVisibility() {
		const selected = form.querySelector('input[name="Input.Type"]:checked');
		const isIncome = selected !== null && selected.value === 'Income';

		categoryField.classList.toggle('is-collapsed', isIncome);
		categoryField.inert = isIncome;
		if (isIncome) {
			categorySelect.value = '';
		}

	}
	// La click in campul cu suma, selectez tot textul, scriu direct peste "0"
	typeRadios.forEach(radio => radio.addEventListener('change', updateCategoryVisibility));

	amountInput.addEventListener('focus', () => amountInput.select());

	updateCategoryVisibility();
});