document.addEventListener("DOMContentLoaded", function () {
    initializeSaleItemForm();
    initializeCreateSaleForm();
    initializeCreatePurchaseForm();
    initializePaymentForm();
    initializeCashierPicker();
    initializeInventoryTransactionForm();
});

function initializeSaleItemForm() {
    const productSelect = document.getElementById("P_Id");
    const unitPriceInput = document.getElementById("Unit_Price");
    const quantityInput = document.getElementById("Quantity");
    const discountInput = document.getElementById("Discount");
    const taxInput = document.getElementById("Tax_Amount");
    const totalPreview = document.getElementById("Line_Total_Preview");
    const lineTotalInput = document.getElementById("Line_Total");

    if (!productSelect || !unitPriceInput || !quantityInput || !discountInput || !taxInput || !totalPreview) {
        return;
    }

    const updatePreview = function () {
        const unitPrice = Number(unitPriceInput.value);
        const quantity = Number(quantityInput.value);
        const selectedOption = productSelect.selectedOptions[0];
        const taxRate = Number(selectedOption ? selectedOption.dataset.taxRate || 0 : 0);
        const subtotal = unitPrice * quantity;
        const tax = roundAwayFromZero(subtotal * taxRate / 100);
        const total = subtotal + tax;
        discountInput.value = "0";
        taxInput.value = String(tax);
        const value = Number.isFinite(total) ? String(roundAwayFromZero(total)) : "0";
        totalPreview.value = value;
        if (lineTotalInput) {
            lineTotalInput.value = value;
        }
    };

    productSelect.addEventListener("change", function () {
        const selectedOption = productSelect.selectedOptions[0];
        unitPriceInput.value = selectedOption ? selectedOption.dataset.sellingPrice || "" : "";
        updatePreview();
    });

    quantityInput.addEventListener("input", updatePreview);
    updatePreview();
}

function roundAwayFromZero(value) {
    return value < 0 ? -Math.round(-value) : Math.round(value);
}

function initializeCreateSaleForm() {
    const form = document.getElementById("createSaleForm");
    const rows = document.getElementById("saleItems");
    const template = document.getElementById("saleItemTemplate");
    const addButton = document.getElementById("addSaleItem");
    if (!form || !rows || !template || !addButton) {
        return;
    }

    const updateNames = function () {
        rows.querySelectorAll(".sale-item-row").forEach(function (row, index) {
            row.querySelectorAll("[data-field]").forEach(function (field) {
                field.name = `Sale_Details[${index}].${field.dataset.field}`;
            });
        });
    };

    const updateRow = function (row) {
        const productSelect = row.querySelector('[data-field="P_Id"]');
        const option = productSelect.selectedOptions[0];
        const unitPrice = Number(option ? option.dataset.sellingPrice || 0 : 0);
        const taxRate = Number(option ? option.dataset.taxRate || 0 : 0);
        const quantity = Number(row.querySelector('[data-field="Quantity"]').value || 0);
        const subtotal = unitPrice * quantity;
        const tax = roundAwayFromZero(subtotal * taxRate / 100);
        const lineTotal = roundAwayFromZero(subtotal + tax);

        row.querySelector('[data-field="Unit_Price"]').value = String(unitPrice);
        row.querySelector('[data-field="Discount"]').value = "0";
        row.querySelector('[data-field="Tax_Amount"]').value = String(tax);
        row.querySelector('[data-field="Line_Total"]').value = String(lineTotal);
    };

    const updateTotals = function () {
        let subtotal = 0;
        let tax = 0;
        let total = 0;
        rows.querySelectorAll(".sale-item-row").forEach(function (row) {
            updateRow(row);
            const price = Number(row.querySelector('[data-field="Unit_Price"]').value || 0);
            const quantity = Number(row.querySelector('[data-field="Quantity"]').value || 0);
            subtotal += price * quantity;
            tax += Number(row.querySelector('[data-field="Tax_Amount"]').value || 0);
            total += Number(row.querySelector('[data-field="Line_Total"]').value || 0);
        });
        document.getElementById("saleSubtotal").value = String(roundAwayFromZero(subtotal));
        document.getElementById("saleTax").value = String(tax);
        document.getElementById("saleGrandTotal").value = String(total);
    };

    const attachRowEvents = function (row) {
        row.querySelector('[data-field="P_Id"]').addEventListener("change", updateTotals);
        row.querySelector('[data-field="Quantity"]').addEventListener("input", updateTotals);
    };

    addButton.addEventListener("click", function () {
        const index = rows.querySelectorAll(".sale-item-row").length;
        const row = template.content.firstElementChild.cloneNode(true);
        row.querySelectorAll("[data-field]").forEach(function (field) {
            field.name = `Sale_Details[${index}].${field.dataset.field}`;
        });
        rows.appendChild(row);
        attachRowEvents(row);
        updateTotals();
    });

    rows.addEventListener("click", function (event) {
        const button = event.target.closest("[data-remove-sale-item]");
        if (button) {
            button.closest(".sale-item-row").remove();
            updateNames();
            updateTotals();
        }
    });

    rows.querySelectorAll(".sale-item-row").forEach(attachRowEvents);
    form.addEventListener("submit", updateNames);
    updateNames();
    updateTotals();
}

function initializeCreatePurchaseForm() {
    const form = document.getElementById("createPurchaseForm");
    const rows = document.getElementById("purchaseItems");
    const template = document.getElementById("purchaseItemTemplate");
    const addButton = document.getElementById("addPurchaseItem");
    if (!form || !rows || !template || !addButton) {
        return;
    }

    const updateNames = function () {
        rows.querySelectorAll(".purchase-item-row").forEach(function (row, index) {
            row.querySelectorAll("[data-field]").forEach(function (field) {
                field.name = `Purchase_Details[${index}].${field.dataset.field}`;
            });
        });
    };

    const updateTotals = function () {
        let total = 0;
        rows.querySelectorAll(".purchase-item-row").forEach(function (row) {
            const quantity = Number(row.querySelector('[data-field="Quantity"]').value || 0);
            const unitCost = Number(row.querySelector('[data-field="Cost_Price"]').value || 0);
            const discount = Number(row.querySelector('[data-field="Discount"]').value || 0);
            const tax = Number(row.querySelector('[data-field="Tax_Amount"]').value || 0);
            const lineTotal = roundAwayFromZero(quantity * unitCost - discount + tax);
            row.querySelector('[data-field="Line_Total"]').value = String(lineTotal);
            total += lineTotal;
        });
        document.getElementById("purchaseTotal").value = String(total);
    };

    const attachRowEvents = function (row) {
        const productSelect = row.querySelector('[data-field="Product_P_Id"]');
        productSelect.addEventListener("change", function () {
            const option = productSelect.selectedOptions[0];
            const costPrice = Number(option ? option.dataset.costPrice || 0 : 0);
            const taxRate = Number(option ? option.dataset.taxRate || 0 : 0);
            const quantity = Number(row.querySelector('[data-field="Quantity"]').value || 0);
            row.querySelector('[data-field="Cost_Price"]').value = String(costPrice);
            row.querySelector('[data-field="Tax_Amount"]').value = String(
                roundAwayFromZero(costPrice * quantity * taxRate / 100));
            updateTotals();
        });
        ["Quantity", "Cost_Price", "Discount", "Tax_Amount"].forEach(function (fieldName) {
            row.querySelector(`[data-field="${fieldName}"]`).addEventListener("input", updateTotals);
        });
    };

    addButton.addEventListener("click", function () {
        const index = rows.querySelectorAll(".purchase-item-row").length;
        const row = template.content.firstElementChild.cloneNode(true);
        row.querySelectorAll("[data-field]").forEach(function (field) {
            field.name = `Purchase_Details[${index}].${field.dataset.field}`;
        });
        rows.appendChild(row);
        attachRowEvents(row);
        updateTotals();
    });

    rows.addEventListener("click", function (event) {
        const button = event.target.closest("[data-remove-purchase-item]");
        if (button) {
            button.closest(".purchase-item-row").remove();
            updateNames();
            updateTotals();
        }
    });

    rows.querySelectorAll(".purchase-item-row").forEach(attachRowEvents);
    form.addEventListener("submit", updateNames);
    updateNames();
    updateTotals();
}

function initializePaymentForm() {
    const saleSelect = document.getElementById("S_Id");
    const amountInput = document.getElementById("Amount");
    if (!saleSelect || !amountInput) {
        return;
    }

    const updateAmount = function () {
        const option = saleSelect.selectedOptions[0];
        amountInput.value = option ? option.dataset.grandTotal || "" : "";
    };
    saleSelect.addEventListener("change", updateAmount);
    updateAmount();
}

function initializeCashierPicker() {
    const form = document.getElementById("createSaleForm");
    const branchSelect = document.getElementById("B_Id");
    const cashierSelect = document.getElementById("User_Id");
    const errorElement = document.getElementById("cashierLoadError");
    if (!form || !branchSelect || !cashierSelect || !errorElement) {
        return;
    }

    const loadCashiers = async function () {
        const branchId = branchSelect.value;
        const selectedUserId = cashierSelect.value;
        cashierSelect.replaceChildren(new Option(branchId ? "Loading cashiers..." : "Select a branch first", ""));
        cashierSelect.disabled = !branchId;
        errorElement.textContent = "";
        if (!branchId) {
            return;
        }

        try {
            const url = new URL(form.dataset.cashierUrl, window.location.origin);
            url.searchParams.set("branchId", branchId);
            const response = await fetch(url);
            if (!response.ok) {
                throw new Error("Unable to load cashiers for the selected branch.");
            }

            const cashiers = await response.json();
            cashierSelect.replaceChildren(new Option("Select a cashier", ""));
            cashiers.forEach(function (cashier) {
                const option = new Option(cashier.displayName, cashier.userId);
                cashierSelect.add(option);
            });
            cashierSelect.value = selectedUserId;
            cashierSelect.disabled = false;
            if (cashiers.length === 0) {
                errorElement.textContent = "No cashiers are assigned to this branch.";
            }
        } catch (error) {
            cashierSelect.replaceChildren(new Option("Cashiers could not be loaded", ""));
            cashierSelect.disabled = true;
            errorElement.textContent = error.message;
        }
    };

    branchSelect.addEventListener("change", loadCashiers);
    if (branchSelect.value) {
        loadCashiers();
    }
}

function initializeInventoryTransactionForm() {
    const typeSelect = document.getElementById("Trans_Type");
    const quantityInput = document.getElementById("Quantity");
    const quantityLabel = document.getElementById("quantityLabel");
    const quantityHelp = document.getElementById("quantityHelp");

    if (!typeSelect || !quantityInput || !quantityLabel || !quantityHelp) {
        return;
    }

    const updateQuantityMeaning = function () {
        if (typeSelect.value === "Adjustment") {
            quantityLabel.textContent = "Physical count";
            quantityHelp.textContent = "Enter the actual quantity currently on hand; zero is allowed.";
            quantityInput.min = "0";
        } else {
            quantityLabel.textContent = "Quantity";
            quantityHelp.textContent = "Enter the amount to add or remove.";
            quantityInput.min = "0.001";
        }
    };

    typeSelect.addEventListener("change", updateQuantityMeaning);
    updateQuantityMeaning();
}
