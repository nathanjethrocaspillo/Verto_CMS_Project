// Position the "Explore Our Work" button between carousel and services section
function positionExploreButton() {
    const exploreButton = document.getElementById('exploreButton');
    const carousel = document.querySelector('.hero-carousel');
    const servicesSection = document.querySelector('.services-section');

    if (exploreButton && carousel && servicesSection) {
        // Get the bottom position of carousel and top position of services
        const carouselRect = carousel.getBoundingClientRect();
        const servicesRect = servicesSection.getBoundingClientRect();

        // Calculate the middle point between sections (absolute position from top of page)
        const scrollTop = window.pageYOffset || document.documentElement.scrollTop;
        const carouselBottom = carouselRect.bottom + scrollTop;
        const servicesTop = servicesRect.top + scrollTop;
        const middlePoint = carouselBottom + ((servicesTop - carouselBottom) / 2);

        // Position the button at the middle point, hugging the right edge
        exploreButton.style.position = 'absolute';
        exploreButton.style.top = middlePoint + 'px';
        exploreButton.style.right = '0';
        exploreButton.style.transform = 'translateY(-50%)';
    }
}

// Run on page load
window.addEventListener('load', positionExploreButton);

// Run on window resize only (removed scroll listener)
window.addEventListener('resize', positionExploreButton);