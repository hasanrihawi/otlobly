(function () {
    'use strict';

    angular
        .module('app.widgets')
        .service('askDialog', askDialog);

    askDialog.$inject = ['exception'];
    /* @ngInject */
    function askDialog(exception) {
        var gs = {};
        gs.confirm = function (message, type, title, confirmButtonText, sucessfulMessage, functionAfterConfirm) {
            swal({
                title: title,
                text: message,
                type: type,
                showCancelButton: true,
                confirmButtonColor: "#F44336",
                confirmButtonText: confirmButtonText,
                closeOnConfirm: false
            }, function () {
                functionAfterConfirm();
                swal("Done!", sucessfulMessage, "success");
            });
        }

        return gs;


    }

    

})();

