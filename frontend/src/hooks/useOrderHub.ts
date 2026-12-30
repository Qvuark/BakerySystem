import { useEffect, useRef } from 'react'
import * as signalR from '@microsoft/signalr'

export interface OrderCreatedEvent {
  orderId: string
}

export interface StatusChangedEvent {
  orderId: string
  oldStatus: string
  newStatus: string
  updatedAt: string
}

export function useOrderHub(
  onOrderCreated: (event: OrderCreatedEvent) => void,
  onStatusChanged: (event: StatusChangedEvent) => void,
) {
  const createdRef = useRef(onOrderCreated)
  const changedRef = useRef(onStatusChanged)

  useEffect(() => { createdRef.current = onOrderCreated }, [onOrderCreated])
  useEffect(() => { changedRef.current = onStatusChanged }, [onStatusChanged])

  useEffect(() => {
    const conn = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/orders')
      .withAutomaticReconnect()
      .build()

    conn.on('OrderCreated', (event: OrderCreatedEvent) => createdRef.current(event))
    conn.on('OrderStatusChanged', (event: StatusChangedEvent) => changedRef.current(event))
    conn.start().catch(err => console.error('SignalR failed:', err))

    return () => { conn.stop() }
  }, [])
}
