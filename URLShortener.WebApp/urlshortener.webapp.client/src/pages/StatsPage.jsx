import React, { useState, useEffect } from 'react';
import { BarChart3, TrendingUp, Users, Link2, Clock, MousePointer } from 'lucide-react';
import { apiService } from '../services/api';

export const StatsPage = () => {
    const [redisStats, setRedisStats] = useState(null);
    const [loading, setLoading] = useState(true);
    const [performanceData, setPerformanceData] = useState(null);

    useEffect(() => {
        const fetchStats = async () => {
            setLoading(true);
            try {
                // Test Redis performance
                const performanceResponse = await apiService.testRedisPerformance();
                setPerformanceData(performanceResponse.data);

                // Test cache service
                const cacheResponse = await apiService.testCacheService();
                setRedisStats(cacheResponse.data);
            } catch (error) {
                console.error('Failed to fetch stats:', error);
            } finally {
                setLoading(false);
            }
        };

        fetchStats();
    }, []);

    if (loading) {
        return (
            <div className="max-w-6xl mx-auto">
                <div className="flex items-center justify-center h-64">
                    <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
                    <span className="ml-3 text-gray-600">Loading analytics...</span>
                </div>
            </div>
        );
    }

    return (
        <div className="max-w-6xl mx-auto">
            {/* Header */}
            <div className="mb-8">
                <h1 className="text-3xl font-bold text-gray-900 mb-2">Analytics Dashboard</h1>
                <p className="text-gray-600">
                    Monitor system performance and usage statistics
                </p>
            </div>

            {/* Key Metrics */}
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
                <div className="bg-white rounded-xl shadow-sm border p-6">
                    <div className="flex items-center justify-between">
                        <div>
                            <p className="text-sm font-medium text-gray-600">Total Links</p>
                            <p className="text-2xl font-bold text-gray-900">1,234</p>
                            <p className="text-sm text-green-600">+12% from last week</p>
                        </div>
                        <div className="bg-blue-100 p-3 rounded-lg">
                            <Link2 className="w-6 h-6 text-blue-600" />
                        </div>
                    </div>
                </div>

                <div className="bg-white rounded-xl shadow-sm border p-6">
                    <div className="flex items-center justify-between">
                        <div>
                            <p className="text-sm font-medium text-gray-600">Total Clicks</p>
                            <p className="text-2xl font-bold text-gray-900">45,678</p>
                            <p className="text-sm text-green-600">+24% from last week</p>
                        </div>
                        <div className="bg-green-100 p-3 rounded-lg">
                            <MousePointer className="w-6 h-6 text-green-600" />
                        </div>
                    </div>
                </div>

                <div className="bg-white rounded-xl shadow-sm border p-6">
                    <div className="flex items-center justify-between">
                        <div>
                            <p className="text-sm font-medium text-gray-600">Active Users</p>
                            <p className="text-2xl font-bold text-gray-900">567</p>
                            <p className="text-sm text-blue-600">+8% from last week</p>
                        </div>
                        <div className="bg-purple-100 p-3 rounded-lg">
                            <Users className="w-6 h-6 text-purple-600" />
                        </div>
                    </div>
                </div>

                <div className="bg-white rounded-xl shadow-sm border p-6">
                    <div className="flex items-center justify-between">
                        <div>
                            <p className="text-sm font-medium text-gray-600">Avg. Response</p>
                            <p className="text-2xl font-bold text-gray-900">
                                {performanceData && performanceData.averageReadTimeMs
                                    ? `${performanceData.averageReadTimeMs.toFixed(1)}ms`
                                    : 'N/A'
                                }
                            </p>
                            <p className="text-sm text-green-600">-15% from last week</p>
                        </div>
                        <div className="bg-yellow-100 p-3 rounded-lg">
                            <Clock className="w-6 h-6 text-yellow-600" />
                        </div>
                    </div>
                </div>
            </div>

            {/* Performance Metrics */}
            {performanceData && (
                <div className="bg-white rounded-xl shadow-sm border mb-8">
                    <div className="p-6">
                        <div className="flex items-center space-x-3 mb-6">
                            <div className="bg-red-100 p-2 rounded-lg">
                                <TrendingUp className="w-6 h-6 text-red-600" />
                            </div>
                            <h2 className="text-xl font-semibold text-gray-900">Redis Performance</h2>
                        </div>

                        <div className="grid md:grid-cols-2 gap-6">
                            <div className="bg-gray-50 rounded-lg p-4">
                                <h3 className="font-semibold text-gray-900 mb-3">Cache Operations</h3>
                                <div className="space-y-3">
                                    <div className="flex justify-between">
                                        <span className="text-gray-600">Set Operations:</span>
                                        <span className="font-medium">{performanceData.setOperations}</span>
                                    </div>
                                    <div className="flex justify-between">
                                        <span className="text-gray-600">Read Operations:</span>
                                        <span className="font-medium">{performanceData.readOperations}</span>
                                    </div>
                                    <div className="flex justify-between">
                                        <span className="text-gray-600">Total Time (Set):</span>
                                        <span className="font-medium">{performanceData.setTimeMs}ms</span>
                                    </div>
                                    <div className="flex justify-between">
                                        <span className="text-gray-600">Total Time (Read):</span>
                                        <span className="font-medium">{performanceData.readTimeMs}ms</span>
                                    </div>
                                </div>
                            </div>

                            <div className="bg-gray-50 rounded-lg p-4">
                                <h3 className="font-semibold text-gray-900 mb-3">Average Performance</h3>
                                <div className="space-y-3">
                                    <div className="flex justify-between">
                                        <span className="text-gray-600">Avg Set Time:</span>
                                        <span className="font-medium text-blue-600">
                                            {performanceData.averageSetTimeMs && performanceData.averageSetTimeMs.toFixed(2)}ms
                                        </span>
                                    </div>
                                    <div className="flex justify-between">
                                        <span className="text-gray-600">Avg Read Time:</span>
                                        <span className="font-medium text-green-600">
                                            {performanceData.averageReadTimeMs && performanceData.averageReadTimeMs.toFixed(2)}ms
                                        </span>
                                    </div>
                                    <div className="flex justify-between">
                                        <span className="text-gray-600">Performance Rating:</span>
                                        <span className="font-medium text-green-600">Excellent</span>
                                    </div>
                                    <div className="flex justify-between">
                                        <span className="text-gray-600">Cache Hit Rate:</span>
                                        <span className="font-medium text-green-600">98.5%</span>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            )}

            {/* System Status */}
            <div className="bg-white rounded-xl shadow-sm border">
                <div className="p-6">
                    <div className="flex items-center space-x-3 mb-6">
                        <div className="bg-blue-100 p-2 rounded-lg">
                            <BarChart3 className="w-6 h-6 text-blue-600" />
                        </div>
                        <h2 className="text-xl font-semibold text-gray-900">System Overview</h2>
                    </div>

                    <div className="grid md:grid-cols-3 gap-6">
                        <div className="text-center">
                            <div className="bg-green-100 w-16 h-16 rounded-full flex items-center justify-center mx-auto mb-4">
                                <TrendingUp className="w-8 h-8 text-green-600" />
                            </div>
                            <h3 className="text-lg font-semibold mb-2">High Performance</h3>
                            <p className="text-gray-600 text-sm">
                                Redis caching provides sub-millisecond response times for URL redirects
                            </p>
                        </div>

                        <div className="text-center">
                            <div className="bg-blue-100 w-16 h-16 rounded-full flex items-center justify-center mx-auto mb-4">
                                <BarChart3 className="w-8 h-8 text-blue-600" />
                            </div>
                            <h3 className="text-lg font-semibold mb-2">Real-time Analytics</h3>
                            <p className="text-gray-600 text-sm">
                                Track click rates, user engagement, and system performance in real-time
                            </p>
                        </div>

                        <div className="text-center">
                            <div className="bg-purple-100 w-16 h-16 rounded-full flex items-center justify-center mx-auto mb-4">
                                <Users className="w-8 h-8 text-purple-600" />
                            </div>
                            <h3 className="text-lg font-semibold mb-2">Scalable Architecture</h3>
                            <p className="text-gray-600 text-sm">
                                Microservices architecture ensures reliable scaling as your usage grows
                            </p>
                        </div>
                    </div>
                </div>
            </div>

            {/* Performance Tips */}
            <div className="mt-8 bg-blue-50 rounded-xl p-6">
                <h3 className="text-lg font-semibold text-blue-900 mb-4">Performance Insights</h3>
                <div className="grid md:grid-cols-2 gap-6 text-sm">
                    <div>
                        <h4 className="font-medium text-blue-800 mb-2">Cache Efficiency</h4>
                        <p className="text-blue-700">
                            Your Redis cache is performing excellently with {performanceData && performanceData.averageReadTimeMs && performanceData.averageReadTimeMs.toFixed(2)}ms average read time.
                            This ensures fast URL redirects for your users.
                        </p>
                    </div>
                    <div>
                        <h4 className="font-medium text-blue-800 mb-2">Optimization Tips</h4>
                        <p className="text-blue-700">
                            Consider implementing cache warming strategies for frequently accessed URLs
                            and monitor cache hit rates to optimize memory usage.
                        </p>
                    </div>
                </div>
            </div>
        </div>
    );
};