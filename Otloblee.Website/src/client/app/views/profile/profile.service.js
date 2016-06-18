(function () {
    'use strict';

    angular
        .module('app.views')
        .factory('profileService', profileService);

    profileService.$inject = ['$http', '$location', 'common', 'exception', 'auth'];
    /* @ngInject */
    function profileService($http, $location, common, exception, auth) {
        var logger = common.logger;
        var service = {
            getMyInfo: getMyInfo,
            getMyAddress: getAddress,
            getLastOrders: getLastOrders,
            updateMyInfo: updateMyInfo
        };

        return service;

        function getMyInfo(userId) {
            return $http.get('api/account/get?id=A144AAE4-3022-43C0-9A94-AEC8FBB6B0DE')
                .then(getUserInfoComplete)
                .catch(function (message) {
                    exception.catcher('XHR Failed for Getting Restaurants')(message);
                });

            function getUserInfoComplete(data, status, headers, config) {
                return data.data.result;
            }
            //return common.$q.when(auth.user);
        }

        function getAddress(userId) {
            return $http.get('api/account/get?id=A144AAE4-3022-43C0-9A94-AEC8FBB6B0DE')
                .then(getUserInfoComplete)
                .catch(function (message) {
                    exception.catcher('XHR Failed for Getting Restaurants')(message);
                });

            function getUserInfoComplete(data, status, headers, config) {
                return data.data.result.fullAddress;
            }
        }

            function getLastOrders() {

            }

function updateMyInfo(info) {
     return $http.post('api/account/update',info)
            .then(getAllRestaurantsComplete)
            .catch(function (message) {
                exception.catcher('XHR Failed for Getting Restaurants')(message);
            });

            function getAllRestaurantsComplete(data, status, headers, config) {
                return data.data.result;
            }
}

        }
    })();


