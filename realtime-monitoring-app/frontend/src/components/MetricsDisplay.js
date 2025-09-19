import React, { useEffect, useState } from 'react';
import axios from 'axios';

const MetricsDisplay = () => {
    const [metrics, setMetrics] = useState({ cpu: 0, ram: 0 });

    const fetchMetrics = async () => {
        try {
            const response = await axios.get('/api/metrics');
            setMetrics(response.data);
        } catch (error) {
            console.error('Error fetching metrics:', error);
        }
    };

    useEffect(() => {
        const interval = setInterval(() => {
            fetchMetrics();
        }, 5000); // Fetch metrics every 5 seconds

        return () => clearInterval(interval);
    }, []);

    return (
        <div>
            <h1>Real-Time CPU and RAM Usage</h1>
            <p>CPU Usage: {metrics.cpu}%</p>
            <p>RAM Usage: {metrics.ram}%</p>
        </div>
    );
};

export default MetricsDisplay;