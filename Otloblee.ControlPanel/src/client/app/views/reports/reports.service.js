(function () {
    'use strict';

    angular
        .module('app.views')
        .factory('reportsService', reportsService);

    reportsService.$inject = ['$http', '$location', 'common', 'exception'];
    /* @ngInject */
    function reportsService($http, $location, common, exception) {

        var logger = common.logger;

        var service = {
           
        };

        return service;

      

    }

})();
