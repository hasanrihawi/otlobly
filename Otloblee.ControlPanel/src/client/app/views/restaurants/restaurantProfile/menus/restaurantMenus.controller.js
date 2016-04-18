(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantMenus', restaurantMenus);

    restaurantMenus.$inject = ['common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog'];

    function restaurantMenus(common, $stateParams, growlService, restaurantsService, askDialog) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;
        vm.edit = 'تعديل';
        activate();

        function activate() {
        }

    }
})();
