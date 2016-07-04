(function () {
    'use strict';

    angular
        .module('app.views')
        .factory('restaurantsService', restaurantsService);

    restaurantsService.$inject = ['$http', '$location', 'common', 'exception', '$cookieStore'];
    /* @ngInject */
    function restaurantsService($http, $location, common, exception, $cookieStore) {
        var logger = common.logger;
        var veiwResturantsNumber = 5;
        var localRestaurantInfo = null;
        var localMenusCategorise = null;
        var localAllRestaurants = null;
        var countries=null;
        var foodTypes= null;
        var restaurantFilters = {
            type: "",
            distance: 5
        };
        var filterByType = [];
        var bill = {
            total: 0,
            subTotal: 0,
            deliveryFees: 0,
            orders: []
        };
        var localMenus = null;
        var currentLocation = null;
        var selectedResturantId;
        var service = {
            getAll: getAllRestaurants,
            showMoreRestaurants: showMoreRestaurants,
            getTopRatedRestaurants:getTopRatedRestaurants,
            getLocation: getLocation,
            setLocation: setLocation,
            getById: getLocalRestaurantInfo,
            submitOrder: submitOrder,
            addToFilterByType: addToFilterByType,
            filter:{
                    setTypeFilter: setTypeFilter,
                    getTypeFilter:getTypeFilter,
                    clearTypeFilter:clearTypeFilter
            },
            bill: {
                get: getBill,
                set: setBill,
                clear: clearBill,
                isVar: isBillContainOrders
            },
            
            Menus: {
                getById: getLocalRestaurantInfo
            },

            general: {
                countries: getCountries,
                foodTypes: getFoodTypes,
                resturantTypes: getRestaurantTypes
            }
        };

        return service;

        function addToFilterByType(filter) {
            filterByType.push(filter);
        }

        function getLang() {
            return 'Ar';
        }

        function getBill() {
            return bill;
        }
        function setBill(newBill) {
            bill = newBill;
        }
        function clearBill() {
            bill = {
                total: 0,
                subTotal: 0,
                deliveryFees: 0,
                orders: []
            };
        }
        function setTypeFilter(type) {
            restaurantFilters.type = type;
        }
        function getTypeFilter(type) {
            return restaurantFilters.type;
        }
        function clearTypeFilter(type) {
            restaurantFilters.type = "";
        }
        function isBillContainOrders() {
            if (bill.subTotal > 0) {
                return true;
            } else
                return false;
        }

        function submitOrder(order) {
            return $http.post('api/order/Add', {
                paymentType: order.paymentType,
                deliveryAddress: order.fullAddress,
                userNotes: order.userNotes,
                userId: order.userId,
                firstName: order.firstName,
                lastName: order.lastName,
                phoneNumber: order.phoneNumber,
                fullAddress: order.fullAddress,
                restaurantId: order.restaurantId,
                orderDetails: order.orderDetails,
            })
                .then(addNewRestaurantComplete)
                .catch(function (message) {
                    exception.catcher('XHR Failed for submit Order')(message);
                });

            function addNewRestaurantComplete(data, status, headers, config) {
                console.log(data);
                return data.data;

            }

        }
        function getLocation() {
            if (currentLocation == null && !$cookieStore.get('location')) {
                return null;
            }
            if ($cookieStore.get('location')) {
                currentLocation = $cookieStore.get('location');
                return currentLocation;
            } else
                return currentLocation;
        }

        function setLocation(lat, lng) {
            currentLocation = lng + "," + lat;
            $cookieStore.remove('location');
            $cookieStore.put('location', currentLocation);
        }

        function getLocalRestaurantInfo(id) {
            console.log('----------');
            console.log(id);
            console.log(localMenus);

            if (localAllRestaurants) {
                for (var i = 0; i < localAllRestaurants.length; i++) {
                    if (id === localAllRestaurants[i].id) {
                        return common.$q.when(localAllRestaurants[i]);
                    }
                }
            } else
                return common.$q.when(null);

        }

        function addNewRestaurant(restaurantInfo) {
            return $http.post('api/Restaurant/Add', {
                nameArabic: restaurantInfo.nameArabic,
                nameEnglish: restaurantInfo.nameEnglish,
                country: restaurantInfo.country,
                phoneNumber1: restaurantInfo.phoneNumber1,
                email: restaurantInfo.email,
                feesPaymentType: restaurantInfo.feesPaymentType,
                fees: restaurantInfo.fees,
                startWorkTime: '08:00',
                endWorkTime: '23:59'
            })
                .then(addNewRestaurantComplete)
                .catch(function (message) {
                    exception.catcher('XHR Failed for add new restaurant')(message);
                });

            function addNewRestaurantComplete(data, status, headers, config) {
                console.log(data);
                return data.data;

            }
        }

        function showMoreRestaurants() {
            veiwResturantsNumber = veiwResturantsNumber + 5;
            var showAll = false;
            if (localAllRestaurants.length <= veiwResturantsNumber) {
                veiwResturantsNumber = localAllRestaurants.length;
                showAll = true;
            };
            return common.$q.when({ showAll: showAll, MaxLength: localAllRestaurants.length });
        }
        
        function getTopRatedRestaurants() {
            
        }

        function getAllRestaurants(forceToUpdate) {
            if (localAllRestaurants && !forceToUpdate) {
                var returnedItems = [];
                for (var index = 0; index < veiwResturantsNumber; index++) {
                    returnedItems.push(localAllRestaurants[index]);
                }
                return common.$q.when(returnedItems);
            }
            var typeFilter = '';

            if (restaurantFilters.type != "") {
                typeFilter = '?CategoryType=' + restaurantFilters.type;
            }

            return $http.get('api/Restaurant/SearchSummary?DisplayCount=10')
                .then(getAllRestaurantsComplete)
                .catch(function (message) {
                    exception.catcher('XHR Failed for Getting Restaurants')(message);
                });
            function getAllRestaurantsComplete(data, status, headers, config) {
                localAllRestaurants = data.data.result;

                console.log(data.data.result);
                if (localAllRestaurants.length <= veiwResturantsNumber) {
                    veiwResturantsNumber = localAllRestaurants.length;
                }
                var returnedItems = [];
                for (var index = 0; index < veiwResturantsNumber; index++) {
                    returnedItems.push(localAllRestaurants[index]);
                }
                return returnedItems;
            }
        }
        function doFilterByType(restarants) {
            var restaurantsToView = [];
            for (var i = 0; i < restarants.length; i++) {
                for (var j = 0; j < restarants[i].menus.length; j++) {
                    if (filterByType.indexOf(restarants[i].menus[j].categoryName) > -1) {
                        restaurantsToView.push(restarants[i]);
                        break;
                    }
                }
            }
            return restaurantsToView;

        }

        function getSelectedResturant() {
            console.log(localRestaurantInfo);

            if (localRestaurantInfo) {
                return common.$q.when(localRestaurantInfo);
            }
            return common.$q.when(null);
        }


        function getCountries() {
            return common.$q.when([
                {
                    DisplayName: 'المملكة العربية السعودية',
                    Value: 'المملكة العربية السعودية'
                },
                {
                    DisplayName: 'الامارات العربية',
                    Value: 'الامارات العربية'
                },
                {
                    DisplayName: 'الكويت',
                    Value: 'الكويت'
                },
                {
                    DisplayName: 'تركيا',
                    Value: 'تركيا'
                },
                {
                    DisplayName: 'مصر',
                    Value: 'مصر'
                }
            ]);
        }

        function getFoodTypes() {
            if (foodTypes ) {
                return common.$q.when(foodTypes);
            }
            return $http.get('api/MenuCategory/Search')
                .then(getFoodTypesComplete)
                .catch(function (message) {
                    exception.catcher('XHR Failed for get MenuCategory')(message);
                });

            function getFoodTypesComplete(data, status, headers, config) {
                foodTypes=data.data.result;
                return data.data.result;
            }
        }
        function getRestaurantTypes() {

            return $http.get('api/RestaurantType/Search?Lng=' + getLang())
                .then(RestaurantTypeComplete)
                .catch(function (message) {
                    exception.catcher('XHR Failed for get RestaurantType')(message);
                });

            function RestaurantTypeComplete(data, status, headers, config) {

                return data.data.result;
            }


        }


    }
})();


