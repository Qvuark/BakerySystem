import { ProductCard } from './ProductCard'
import type { CartItem, ProductResponse } from '../../types/api'

interface Props {
  products: ProductResponse[]
  cart: CartItem[]
  onAdd: (product: ProductResponse) => void
  onRemove: (productId: string) => void
}

export function ProductGrid({ products, cart, onAdd, onRemove }: Props) {
  return (
    <div>
      {products.map(product => (
        <ProductCard
          key={product.id}
          product={product}
          cartItem={cart.find(c => c.product.id === product.id)}
          onAdd={onAdd}
          onRemove={onRemove}
        />
      ))}
    </div>
  )
}
