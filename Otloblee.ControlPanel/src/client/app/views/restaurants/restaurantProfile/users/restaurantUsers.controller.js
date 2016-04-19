(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantUsers', restaurantUsers);

    restaurantUsers.$inject = ['common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog'];

    function restaurantUsers(common, $stateParams, growlService, restaurantsService, askDialog) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;

        activate();

        function activate() {
        }

    }
})();
