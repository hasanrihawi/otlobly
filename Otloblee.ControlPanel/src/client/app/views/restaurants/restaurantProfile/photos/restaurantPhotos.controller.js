(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('restaurantPhotos', restaurantPhotos);

    restaurantPhotos.$inject = ['common', '$stateParams', 'growlService', 'restaurantsService', 'askDialog'];

    function restaurantPhotos(common, $stateParams, growlService, restaurantsService, askDialog) {
        /* jshint validthis:true */
        var vm = this;
        var logger = common.logger;

        activate();

        function activate() {
        }

    }
})();
