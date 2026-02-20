$(function () {
    const $tooltip = $('<div class="tooltip-box" id="custom-tooltip"></div>').appendTo('body');

    function showTooltip($elem) {
        const text = $elem.data('tooltip');
        $tooltip.text(text);

        const offset = $elem.offset();
        const tooltipWidth = $tooltip.outerWidth();
        const tooltipHeight = $tooltip.outerHeight();
        const elemHeight = $elem.outerHeight();

        $tooltip.css({
            top: offset.top + elemHeight / 2 - tooltipHeight / 2,
            left: offset.left + $elem.outerWidth() + 30         
        }).fadeIn(200);
    }


    function hideTooltip() {
        $tooltip.fadeOut(150);
    }
    
    $('[data-tooltip]').on('mouseenter focus', function () {
        showTooltip($(this));
    });

    $('[data-tooltip]').on('mouseleave blur', function () {
        hideTooltip();
    });
});
