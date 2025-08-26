function dragAndDrop(className) {
    interact(className).draggable({
        listeners: {
            start(event) {
                // Initialize position data on the element itself
                if (!event.target.dataset.x) {
                    event.target.dataset.x = 0;
                    event.target.dataset.y = 0;
                }
            },
            move(event) {
                // Get current position from dataset
                let x = (parseFloat(event.target.dataset.x) || 0) + event.dx;
                let y = (parseFloat(event.target.dataset.y) || 0) + event.dy;

                // Apply transform
                event.target.style.transform = `translate(${x}px, ${y}px)`;

                // Update dataset
                event.target.dataset.x = x;
                event.target.dataset.y = y;
            },
        },
    });
};

//function getDraggableCoordinates(element) {
//    return {
//        x: parseFloat(element.dataset.x) || 0,
//        y: parseFloat(element.dataset.y) || 0
//    };
//}

function getDraggableCoordinates(elementId) {
    var element = document.getElementById(elementId);
    if (!element) return { x: 0, y: 0 };
    return {
        x: parseFloat(element.dataset.x) || 0,
        y: parseFloat(element.dataset.y) || 0,
    };
};

//function getDraggableCoordinates(className) {
//    interact(className).draggable({
//        listeners: {
//            return(event) {
//                x = (parseFloat(event.target.dataset.x) || 0)
//                y = (parseFloat(event.target.dataset.y) || 0)
//            }
//        },
//    });
//};

//interact('.resizable')
//    .resizable({
//        edges: { top: true, left: true, bottom: true, right: true },
//        listeners: {
//            move: function (event) {
//                let { x, y } = event.target.dataset

//                x = (parseFloat(x) || 0) + event.deltaRect.left
//                y = (parseFloat(y) || 0) + event.deltaRect.top

//                Object.assign(event.target.style, {
//                    width: `${event.rect.width}px`,
//                    height: `${event.rect.height}px`,
//                    transform: `translate(${x}px, ${y}px)`
//                })

//                Object.assign(event.target.dataset, { x, y })
//            }
//        }
//    })