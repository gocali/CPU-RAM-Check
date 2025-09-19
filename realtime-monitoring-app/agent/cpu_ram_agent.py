import psutil
import paho.mqtt.client as mqtt
import time

MQTT_BROKER = "mqtt_broker"  # Replace with your MQTT broker address
MQTT_TOPIC = "metrics/cpu_ram"

def on_connect(client, userdata, flags, rc):
    print("Connected to MQTT Broker with result code: " + str(rc))

def publish_metrics(client):
    while True:
        cpu_usage = psutil.cpu_percent(interval=1)
        ram_usage = psutil.virtual_memory().percent
        metrics = {
            "cpu": cpu_usage,
            "ram": ram_usage
        }
        client.publish(MQTT_TOPIC, str(metrics))
        time.sleep(5)  # Publish every 5 seconds

def main():
    client = mqtt.Client()
    client.on_connect = on_connect
    client.connect(MQTT_BROKER)
    client.loop_start()
    
    publish_metrics(client)

if __name__ == "__main__":
    main()