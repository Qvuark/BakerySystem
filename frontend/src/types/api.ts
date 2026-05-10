export interface ProductResponse {
  id: string
  name: string
  description: string | null
  price: number
  prepTimeMinutes: number
  isAvailable: boolean
  isArchived: boolean
  imageUrl: string | null
  createdAt: string
}

export interface IngredientResponse {
  id: string
  name: string
  unit: string
  stockQuantity: number
  minStock: number
  pricePerUnit: number
  createdAt: string
}

export interface RecipeItemResponse {
  ingredientId: string
  ingredientName: string
  quantity: number
  unit: string
}

export interface CostItemDto {
  ingredientName: string
  quantity: number
  unit: string
  pricePerUnit: number
  totalCost: number
}

export interface ProductCostResponse {
  productId: string
  productName: string
  costPrice: number
  items: CostItemDto[]
}

export interface OrderItemResponse {
  productId: string
  productName: string
  quantity: number
  priceAtOrder: number
  subtotal: number
}

export interface OrderResponse {
  id: string
  customerName: string
  customerPhone: string
  customerEmail: string | null
  status: string
  promoCode: string | null
  totalPrice: number
  discountAmount: number
  finalPrice: number
  estimatedReadyAt: string
  createdAt: string
  items: OrderItemResponse[]
}

export interface PagedResult<T> {
  total: number
  page: number
  pageSize: number
  items: T[]
}

export interface AuditLogResponse {
  id: string
  ingredientId: string
  orderId: string | null
  ingredientName: string
  operation: string
  quantityDelta: number
  stockBefore: number
  stockAfter: number
  createdAt: string
  note: string | null
}

export interface PromoCodeResponse {
  id: string
  code: string
  discountPercent: number
  validFrom: string
  validTo: string
  maxUses: number
  currentUses: number
  isActive: boolean
  createdAt: string
}

export interface PromoValidationResult {
  isValid: boolean
  discountPercent: number | null
  errorCode: string | null
  errorMessage: string | null
}

export interface CartItem {
  product: ProductResponse
  quantity: number
}

export interface SupplyItemResponse {
  ingredientId: string
  name: string
  stockBefore: number
  stockAfter: number
}

export interface SupplyResponse {
  items: SupplyItemResponse[]
}

export interface ApiError {
  message: string
  errors?: Record<string, string[]>
}
