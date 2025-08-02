import React, { useState, useEffect } from 'react';
import { Activity, CheckCircle, XCircle, RefreshCw, Database, Zap } from 'lucide-react';
import { apiService } from '../services/api';

export const HealthPage = () => {
    const [gatewayHealth, setGatewayHealth] = useState(null);
    const [servicesHealth, setServicesHealth] = useState([]);
    const [redisHealth, setRedisHealth] = useState(null);
    const [loading, setLoading] = useState(true);
    const [lastChecked, setLastChecked] = useState(new Date());

    const checkHealth = async () => {
        setLoading(true);
        try {
            // Check gateway health
            const gatewayResponse = await apiService.getHealth();
            setGatewayHealth(gatewayResponse.data);

            // Check downstream services
            try {
                const servicesResponse = await apiService.getServicesHealth();
                setServicesHealth(servicesResponse.data.downstreamServices || []);
            } catch (error) {
                console.error('Failed to check services health:', error);
                setServicesHealth([]);
            }

            // Check Redis health
            try {
                const redisResponse = await apiService.testRedisConnection();
                setRedisHealth(redisResponse.data);
            } catch (error) {
                console.error('Failed to check Redis health:', error);
                setRedisHealth({ status: 'Unhealthy', error: 'Connection failed' });
            }

            setLastChecked(new Date());
        } catch (error) {
            console.error('Failed to check gateway health:', error);
            setGatewayHealth({ status: 'Unhealthy', error: 'Connection failed' });
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        checkHealth();
        // Auto-refresh every 30 seconds
        const interval = setInterval(checkHealth, 30000);
        return () => clearInterval(interval);
    }, []);

    const getStatusIcon = (status) => {
        switch (status.toLowerCase()) {
            case 'healthy':
            case 'success':
                return <CheckCircle className="w-5 h-5 text-green-500" />;
            case 'unhealthy':
            case 'failed':
            case 'error':
                return <XCircle className="w-5 h-5 text-red-500" />;
            default:
                return <Activity className="w-5 h-5 text-yellow-500" />;
        }
    };

    const getStatusColor = (status) => {
        switch (status.toLowerCase()) {
            case 'healthy':
            case 'success':
                return 'bg-green-50 border-green-200 text-green-800';
            case 'unhealthy':
            case 'failed':
            case 'error':
                return 'bg-red-50 border-red-200 text-red-800';
            default:
                return 'bg-yellow-50 border-yellow-200 text-yellow-800';
        }
    };

    return (
        <div className="max-w-6xl mx-auto">
            {/* Header */}
            <div className="flex items-center justify-between mb-8">
                <div>
                    <h1 className="text-3xl font-bold text-gray-900 mb-2">System Health</h1>
                    <p className="text-gray-600">
                        Monitor the health of all microservices and infrastructure components
                    </p>
                </div>
                <button
                    onClick={checkHealth}
                    disabled={loading}
                    className="flex items-center space-x-2 bg-blue-600 hover:bg-blue-700 disabled:bg-gray-400 text-white px-4 py-2 rounded-lg transition duration-200"
                >
                    <RefreshCw className={`w-4 h-4 ${loading ? 'animate-spin' : ''}`} />
                    <span>Refresh</span>
                </button>
            </div>

            {/* Last Checked */}
            <div className="bg-gray-50 rounded-lg p-4 mb-6">
                <p className="text-sm text-gray-600">
                    Last checked: {lastChecked.toLocaleString()}
                </p>
            </div>

            {/* Gateway Health */}
            <div className="bg-white rounded-xl shadow-sm border mb-6">
                <div className="p-6">
                    <div className="flex items-center space-x-3 mb-4">
                        <div className="bg-blue-100 p-2 rounded-lg">
                            <Activity className="w-6 h-6 text-blue-600" />
                        </div>
                        <h2 className="text-xl font-semibold text-gray-900">API Gateway</h2>
                    </div>

                    {gatewayHealth ? (
                        <div className={`rounded-lg border p-4 ${getStatusColor(gatewayHealth.status)}`}>
                            <div className="flex items-center justify-between">
                                <div className="flex items-center space-x-3">
                                    {getStatusIcon(gatewayHealth.status)}
                                    <div>
                                        <p className="font-medium">{gatewayHealth.status}</p>
                                        <p className="text-sm opacity-75">
                                            Service: {gatewayHealth.service} | Environment: {gatewayHealth.environment}
                                        </p>
                                    </div>
                                </div>
                                <div className="text-right">
                                    <p className="text-sm opacity-75">
                                        {new Date(gatewayHealth.timestamp).toLocaleTimeString()}
                                    </p>
                                </div>
                            </div>
                        </div>
                    ) : (
                        <div className="bg-gray-100 rounded-lg p-4">
                            <p className="text-gray-600">Loading gateway status...</p>
                        </div>
                    )}
                </div>
            </div>

            {/* Services Health */}
            <div className="bg-white rounded-xl shadow-sm border mb-6">
                <div className="p-6">
                    <div className="flex items-center space-x-3 mb-4">
                        <div className="bg-purple-100 p-2 rounded-lg">
                            <Database className="w-6 h-6 text-purple-600" />
                        </div>
                        <h2 className="text-xl font-semibold text-gray-900">Microservices</h2>
                    </div>

                    <div className="space-y-4">
                        {servicesHealth.length > 0 ? (
                            servicesHealth.map((service, index) => (
                                <div key={index} className={`rounded-lg border p-4 ${getStatusColor(service.status)}`}>
                                    <div className="flex items-center justify-between">
                                        <div className="flex items-center space-x-3">
                                            {getStatusIcon(service.status)}
                                            <div>
                                                <p className="font-medium">{service.name}</p>
                                                <p className="text-sm opacity-75">
                                                    {service.url}
                                                </p>
                                                {service.error && (
                                                    <p className="text-sm opacity-75 mt-1">
                                                        Error: {service.error}
                                                    </p>
                                                )}
                                            </div>
                                        </div>
                                        <div className="text-right">
                                            <p className="text-sm font-medium">{service.status}</p>
                                            {service.responseTime && (
                                                <p className="text-sm opacity-75">{service.responseTime}</p>
                                            )}
                                        </div>
                                    </div>
                                </div>
                            ))
                        ) : (
                            <div className="bg-gray-100 rounded-lg p-4">
                                <p className="text-gray-600">Loading services status...</p>
                            </div>
                        )}
                    </div>
                </div>
            </div>

            {/* Redis Health */}
            <div className="bg-white rounded-xl shadow-sm border">
                <div className="p-6">
                    <div className="flex items-center space-x-3 mb-4">
                        <div className="bg-red-100 p-2 rounded-lg">
                            <Zap className="w-6 h-6 text-red-600" />
                        </div>
                        <h2 className="text-xl font-semibold text-gray-900">Redis Cache</h2>
                    </div>

                    {redisHealth ? (
                        <div className={`rounded-lg border p-4 ${getStatusColor(redisHealth.status)}`}>
                            <div className="flex items-center justify-between">
                                <div className="flex items-center space-x-3">
                                    {getStatusIcon(redisHealth.status)}
                                    <div>
                                        <p className="font-medium">{redisHealth.status}</p>
                                        <p className="text-sm opacity-75">
                                            {redisHealth.message || 'Redis caching service'}
                                        </p>
                                        {redisHealth.error && (
                                            <p className="text-sm opacity-75 mt-1">
                                                Error: {redisHealth.error}
                                            </p>
                                        )}
                                    </div>
                                </div>
                                <div className="text-right">
                                    <p className="text-sm opacity-75">
                                        {redisHealth.timestamp && new Date(redisHealth.timestamp).toLocaleTimeString()}
                                    </p>
                                    {redisHealth.isConnected !== undefined && (
                                        <p className="text-sm font-medium">
                                            Connection: {redisHealth.isConnected ? 'Active' : 'Inactive'}
                                        </p>
                                    )}
                                </div>
                            </div>
                        </div>
                    ) : (
                        <div className="bg-gray-100 rounded-lg p-4">
                            <p className="text-gray-600">Loading Redis status...</p>
                        </div>
                    )}
                </div>
            </div>

            {/* System Information */}
            <div className="mt-8 bg-gray-50 rounded-xl p-6">
                <h3 className="text-lg font-semibold text-gray-900 mb-4">System Information</h3>
                <div className="grid md:grid-cols-3 gap-6 text-sm">
                    <div>
                        <p className="font-medium text-gray-700">Architecture</p>
                        <p className="text-gray-600">Microservices with API Gateway</p>
                    </div>
                    <div>
                        <p className="font-medium text-gray-700">Cache Layer</p>
                        <p className="text-gray-600">Redis with automatic failover</p>
                    </div>
                    <div>
                        <p className="font-medium text-gray-700">Auto Refresh</p>
                        <p className="text-gray-600">Every 30 seconds</p>
                    </div>
                </div>
            </div>
        </div>
    );
};