const orderStatus = document.getElementById('order-status');
if (orderStatus) {
    const filterOrders = () => {
        for (const card of document.querySelectorAll('.order-card')) {
            card.hidden = orderStatus.value !== '' && card.dataset.state !== orderStatus.value;
        }
    };
    orderStatus.hidden = false;
    orderStatus.addEventListener('change', filterOrders);
    window.addEventListener('pageshow', filterOrders);
}

const printOrder = document.getElementById('print-order');
if (printOrder) {
    printOrder.hidden = false;
    printOrder.addEventListener('click', () => window.print());
}
