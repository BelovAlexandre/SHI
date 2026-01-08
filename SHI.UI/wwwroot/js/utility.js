window.setFocusOnElement = function (elementId) {
    var element = document.getElementById(elementId);
    if (element) {
        element.focus();
    }
}

window.setFocusOnElementQuery = function (selector) {
    setTimeout(function () {
        var element = document.querySelector(selector);
        if (element) {
            element.focus();
        }
    }, 100)

}

window.disableBtn = function (stepTextSelector, byWhomSelector, stepDateSelector, actionSelector) {
    let stepText = document.querySelector(stepTextSelector).value;
    let byWhom = document.querySelector(byWhomSelector).value;
    let stepDate = document.querySelector(stepDateSelector).value;
    let actionElement = document.querySelector(actionSelector);
    
    // Fix: Check for whitespace-only strings using .trim()
    let isDisabled = !stepText.trim() || !byWhom.trim() || !stepDate.trim();
    
    if (actionElement.tagName.toLowerCase() === 'a') { // If it's a link
        if (isDisabled) {
            if (!actionElement.dataset.originalHref) {
                actionElement.dataset.originalHref = actionElement.href;
            }
            actionElement.href = 'javascript:void(0)'; // Makes the link non-functional
            actionElement.style.pointerEvents = 'none'; // Ensures the link doesn't trigger any hover or click events
            actionElement.style.color = 'grey'; // Greys out the link
        } else {
            // Restoring the link to its original functionality
            actionElement.href = actionElement.dataset.originalHref || "#";
            actionElement.style.pointerEvents = 'auto';
            actionElement.style.color = ''; // Return color to the default
        }
    } else if (actionElement.tagName.toLowerCase() === 'button') { // If it's a button
        actionElement.disabled = isDisabled;
    }
}

window.OpenPopup = (url) => {
    // Validate 
    if (!url?.trim()) return console.error('Invalid URL provided.');

    try {
        // Open window
        const popup = window.open(url, '_blank', 'height=690,width=900,scrollbars=yes,resizable=yes');

        // Validate
        if (!popup) return console.error('Popup blocked.');

        // Focus
        popup.focus();
    } catch (e) {
        // Log errors
        console.error(`Popup error: ${e}`);
    }
};

window.SaveToPdf = () => {
    window.print();
}

window.showModal = function (id) {
    const modalElement = document.getElementById(id);
    if (modalElement) {
        // Try Bootstrap 5 first
        if (typeof bootstrap !== 'undefined' && bootstrap.Modal) {
            const modal = new bootstrap.Modal(modalElement);
            modal.show();
        }
        // Fallback to Bootstrap 4 with jQuery
        else if (typeof $ !== 'undefined') {
            $('#' + id).modal('show');
        }
        // Fallback for plain Bootstrap 5 without global bootstrap object
        else {
            // Trigger the modal using data attributes
            modalElement.classList.add('show');
            modalElement.style.display = 'block';
            modalElement.setAttribute('aria-modal', 'true');
            modalElement.removeAttribute('aria-hidden');
            
            // Add backdrop
            const backdrop = document.createElement('div');
            backdrop.className = 'modal-backdrop fade show';
            document.body.appendChild(backdrop);
            document.body.classList.add('modal-open');
        }
    }
};

window.scrollToElement = function (id) {
    var element = document.getElementById(id);
    if (element) {
        element.scrollIntoView({ behavior: 'smooth' });
    }
}

//this method is to move the "Note" icon to the end of the question 
window.moveIcons = function (element, delay = 100) {
    setTimeout(function () {
        var container = document.querySelector(element);

        if (container) {
            // Find the first question mark in the container
            var questionMarkNode = null;
            var nodes = container.querySelectorAll('*');

            for (var i = 0; i < nodes.length; i++) {
                var node = nodes[i];
                var text = node.innerHTML;

                var questionMarkIndex = text.indexOf('?');
                if (questionMarkIndex !== -1) {
                    questionMarkNode = node;
                    break;
                }
            }

            // Remove all existing span icons but keep reference to one
            var spanIcon = container.querySelector('.fa-circle-info.fa-solid.ms-1');
            if (spanIcon) {
                spanIcon.remove(); // Remove the existing span icon from its current position

                if (container.querySelector('.QuestionWrapper')) {
                    // Place the icon at the end if .QuestionWrapper class is found
                    var questionWrapperNode = container.querySelector('.QuestionWrapper');
                    questionWrapperNode.innerHTML += spanIcon.outerHTML;
                } else if (questionMarkNode) {
                    // Insert the span icon after the question mark
                    var questionMarkIndex = questionMarkNode.innerHTML.indexOf('?');
                    var textBeforeQuestionMark = questionMarkNode.innerHTML.substring(0, questionMarkIndex + 1);
                    var textAfterQuestionMark = questionMarkNode.innerHTML.substring(questionMarkIndex + 1);

                    questionMarkNode.innerHTML = `${textBeforeQuestionMark}${spanIcon.outerHTML}${textAfterQuestionMark}`;
                }
            }
        }
    }, delay);
};

//add spacing between questions and question answers, this is due to bad fomatting html from DB
//the problem is that, some question has <span> and some has <p>, the ones with <p> aligned correctly, but the ones with <span> are not
window.addMarginIfClose = function (margin) {
    var mainQuestionWrapper = document.querySelector('.mainQuestionWrapper');
    if (mainQuestionWrapper) {
        var paragraphCount = mainQuestionWrapper.querySelectorAll('p').length;

        if (paragraphCount < 2) { //if there are less than two <p> then the <div> has only <span> and will cause spacing issues
            mainQuestionWrapper.style.marginBottom = margin + "px"; //add spacing to fix spacing issue
        }
    }
};

//for custom tooltip for module questions
window.blazorExtensions = {
    initializeTooltip: function () {
        $('[data-toggle="popover"]').popover();
        //close popover
        $(document).on('click', function (e) {
            $('[data-toggle="popover"], [data-bs-toggle="popover"]').each(function () {
                // Only hide if the click is outside of the popover and the triggering element
                if (!$(this).is(e.target) && $(this).has(e.target).length === 0 && $('.popover').has(e.target).length === 0) {
                    $(this).popover('hide');
                }
            });
        });
    },
};

//508 fix for modal - UPDATED to hide all non-modal content
window.modalFocusTrap = {
    setFocusTrap: function (dotNetHelper, closeMethodName) {
        setTimeout(function () {
            const modal = document.querySelector('[role="dialog"].modal');
            if (!modal) {
                console.error('Modal element not found');
                return;
            }

            const focusableElements = 'button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])';
            const firstFocusableElement = modal.querySelectorAll(focusableElements)[0];
            const focusableContent = modal.querySelectorAll(focusableElements);
            const lastFocusableElement = focusableContent[focusableContent.length - 1];

            //handle tabbing and esc
            function handleKeyDown(e) {
                let isTabPressed = e.key === 'Tab' || e.keyCode === 9;
                let isEscPressed = e.key === 'Escape' || e.keyCode === 27;

                if (isEscPressed) {
                    console.log('Escape key pressed, invoking close method:', closeMethodName);
                    dotNetHelper.invokeMethodAsync(closeMethodName);
                    return;
                }

                if (!isTabPressed) {
                    return;
                }

                if (e.shiftKey) {
                    if (document.activeElement === firstFocusableElement) {
                        lastFocusableElement.focus();
                        e.preventDefault();
                    }
                } else {
                    if (document.activeElement === lastFocusableElement) {
                        firstFocusableElement.focus();
                        e.preventDefault();
                    }
                }
            }

            document.addEventListener('keydown', handleKeyDown);

            // Hide all major page sections from screen readers (except the modal)
            const elementsToHide = [
                'header[role="banner"]',
                'main[role="main"]',
                '.cdc-footer__desktop',
                '.cdc-footer__mobile',
                '.cdc-footer__body',
                '.cdc-footer__agency',
                '.body-wrapper.breadcrumb-share',
                '.body-wrapper.container.justify-content-end' // top navigation bar
            ];

            const hiddenElements = [];
            elementsToHide.forEach(selector => {
                const element = document.querySelector(selector);
                if (element && !element.contains(modal)) {
                    element.setAttribute('aria-hidden', 'true');
                    hiddenElements.push(element);
                }
            });
            
            firstFocusableElement.focus();

            // Store references for cleanup
            modal.focusTrapHandler = handleKeyDown;
            modal.hiddenElements = hiddenElements;
        }, 100); // Delay in milliseconds
    },
    removeFocusTrap: function (triggerElementId) {
        const modal = document.querySelector('[role="dialog"].modal');
        
        // Restore aria-hidden on all elements
        if (modal && modal.hiddenElements) {
            modal.hiddenElements.forEach(element => {
                element.removeAttribute('aria-hidden');
            });
            delete modal.hiddenElements;
        }
        
        if (modal && modal.focusTrapHandler) {
            document.removeEventListener('keydown', modal.focusTrapHandler);
            delete modal.focusTrapHandler;
        }
        
        if (triggerElementId) {
            const triggerElement = document.getElementById(triggerElementId);
            if (triggerElement) {
                triggerElement.focus();
            }
        }
    }
};

// Override Bootstrap modal behavior to prevent aria-hidden on body
window.registerModalHandlers = function() {
    // For Bootstrap 5
    if (typeof bootstrap !== 'undefined' && bootstrap.Modal) {
        const originalShow = bootstrap.Modal.prototype.show;
        const originalHide = bootstrap.Modal.prototype.hide;
        
        bootstrap.Modal.prototype.show = function() {
            originalShow.call(this);
            // Ensure body never has aria-hidden
            setTimeout(() => {
                document.body.removeAttribute('aria-hidden');
            }, 0);
        };
        
        bootstrap.Modal.prototype.hide = function() {
            originalHide.call(this);
            // Cleanup
            setTimeout(() => {
                document.body.removeAttribute('aria-hidden');
                // Remove any aria-hidden from main content
                const mainContent = document.querySelector('main[role="main"]');
                if (mainContent) {
                    mainContent.removeAttribute('aria-hidden');
                }
            }, 0);
        };
    }
    
    // For Bootstrap 4 with jQuery
    if (typeof $ !== 'undefined' && $.fn.modal) {
        $(document).on('show.bs.modal', '.modal', function() {
            setTimeout(() => {
                document.body.removeAttribute('aria-hidden');
            }, 0);
        });
        
        $(document).on('hidden.bs.modal', '.modal', function() {
            setTimeout(() => {
                document.body.removeAttribute('aria-hidden');
            }, 0);
        });
    }
};

// Call on page load
document.addEventListener('DOMContentLoaded', function() {
    window.registerModalHandlers();
});

// Monitor for any modal appearance (including custom Blazor modals)
window.monitorModals = function() {
    // Create a MutationObserver to watch for modals being added/shown
    const observer = new MutationObserver(function(mutations) {
        mutations.forEach(function(mutation) {
            // Check for modals being shown
            const modals = document.querySelectorAll('.modal.show, .modal.d-block');
            if (modals.length > 0) {
                // Remove aria-hidden from body if it exists
                if (document.body.hasAttribute('aria-hidden')) {
                    document.body.removeAttribute('aria-hidden');
                }
            }
            
            // Also check for modal backdrop
            const backdrop = document.querySelector('.modal-backdrop');
            if (backdrop && document.body.hasAttribute('aria-hidden')) {
                document.body.removeAttribute('aria-hidden');
            }
        });
    });

    // Start observing the document with the configured parameters
    observer.observe(document.body, {
        attributes: true,
        attributeFilter: ['class', 'aria-hidden'],
        childList: true,
        subtree: true
    });
    
    // Also monitor attribute changes on body
    const bodyObserver = new MutationObserver(function(mutations) {
        mutations.forEach(function(mutation) {
            if (mutation.type === 'attributes' && mutation.attributeName === 'aria-hidden') {
                // If aria-hidden was added to body and there's a modal showing, remove it
                const modalShowing = document.querySelector('.modal.show, .modal.d-block');
                if (modalShowing && document.body.hasAttribute('aria-hidden')) {
                    document.body.removeAttribute('aria-hidden');
                }
            }
        });
    });
    
    bodyObserver.observe(document.body, {
        attributes: true,
        attributeFilter: ['aria-hidden']
    });
};

// Start monitoring when DOM is ready
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', window.monitorModals);
} else {
    window.monitorModals();
}
//metrics reinitialize for routes
window.initMetrics = function (pageTitle) {
    const ptitle = pageTitle;
    ////check for satellite object per 
    //https://webinfo.cdc.gov/display/WCMSSP/CDC+Metrics+-+Adobe+Launch
    setTimeout(function () {
        if (window.hasOwnProperty('_satellite')) {
            var dataObject = {};
            var _satellite = window._satellite;
            dataObject.ch = "DASH SHI";
            dataObject.pageName = ptitle || document.title;
            _satellite.track('pageview', dataObject);
        }
        console.log("initMetrics...completed")
    }, 500);
}

//to invoke: trigger_interaction( 'CDC_APP_NAME', 'o', 'interaction_value_string' );
//https://webinfo.cdc.gov/display/WCMSSP/CDC+Metrics+-+Adobe+Launch
window.customMetricInit = function trigger_interaction(eventLabel = '', eventType, eventValue) {
    setTimeout(function () {
        try {
            if (window.hasOwnProperty('_satellite')) {
                //console.log('ci-metrics-sending:', 'ci-' + eventLabel + ': ' + eventValue)
                var dataObject = {};
                var _satellite = window._satellite;
                eventType = eventType || 'o';
                dataObject.ch = 'DASH SHI';
                dataObject.pageName = document.title;
                dataObject.label = eventLabel;
                dataObject.interactionType = eventType;
                dataObject.interactionValue = 'ci-' + eventLabel + ': ' + eventValue;
                dataObject.prop46 = window.location.href;
                dataObject.prop73 = window.location.href;
                dataObject.prop41 = 'ci-' + eventLabel + ': ' + eventValue;
                _satellite.track('interaction', dataObject);
                //    console.log('ci-metrics-sent-complete:', 'ci-' + eventLabel + ': ' + eventValue)
            }
        } catch (err) {
            console.log(err);
        }
    }, 500)
}