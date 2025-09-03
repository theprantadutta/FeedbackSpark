'use client'

import { useState } from 'react'
import { useQuery, useMutation } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { formsApi, feedbackApi } from '@/lib/api'

interface FeedbackForm {
  rating: number
  message: string
  userEmail?: string
}

export default function FeedbackWidget({ params }: { params: { publicId: string } }) {
  const [submitted, setSubmitted] = useState(false)
  const [selectedRating, setSelectedRating] = useState(0)

  const { data: form, isLoading } = useQuery({
    queryKey: ['public-form', params.publicId],
    queryFn: () => formsApi.getPublic(params.publicId).then(res => res.data),
  })

  const {
    register,
    handleSubmit,
    formState: { errors },
    setValue,
  } = useForm<FeedbackForm>()

  const submitMutation = useMutation({
    mutationFn: (data: FeedbackForm) => feedbackApi.submit(params.publicId, data),
    onSuccess: () => {
      setSubmitted(true)
    },
  })

  const onSubmit = async (data: FeedbackForm) => {
    if (form?.settings.showRating && selectedRating === 0) {
      return
    }

    const feedbackData = {
      ...data,
      rating: selectedRating || 5,
    }

    submitMutation.mutate(feedbackData)
  }

  const handleRatingClick = (rating: number) => {
    setSelectedRating(rating)
    setValue('rating', rating)
  }

  if (isLoading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-gray-50">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600 mx-auto mb-4"></div>
          <p className="text-gray-600">Loading feedback form...</p>
        </div>
      </div>
    )
  }

  if (!form) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-gray-50">
        <div className="text-center">
          <h1 className="text-2xl font-bold text-gray-900 mb-2">Form Not Found</h1>
          <p className="text-gray-600">The feedback form you're looking for doesn't exist or is no longer active.</p>
        </div>
      </div>
    )
  }

  if (submitted) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-gray-50">
        <div className="max-w-md w-full">
          <div className="card text-center">
            <div className="text-green-500 text-6xl mb-4">✓</div>
            <h1 className="text-2xl font-bold text-gray-900 mb-2">Thank You!</h1>
            <p className="text-gray-600">{form.settings.thankYouMessage}</p>
          </div>
        </div>
      </div>
    )
  }

  return (
    <div className="min-h-screen bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-md mx-auto">
        <div className="card">
          <div className="text-center mb-6">
            <h1 className="text-2xl font-bold text-gray-900 mb-2">{form.title}</h1>
            {form.description && (
              <p className="text-gray-600">{form.description}</p>
            )}
          </div>

          <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
            {form.settings.showRating && (
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-3">
                  {form.settings.ratingLabel}
                </label>
                <div className="flex justify-center space-x-2">
                  {[1, 2, 3, 4, 5].map((star) => (
                    <button
                      key={star}
                      type="button"
                      onClick={() => handleRatingClick(star)}
                      className={`text-3xl transition-colors ${
                        star <= selectedRating
                          ? 'text-yellow-400'
                          : 'text-gray-300 hover:text-yellow-200'
                      }`}
                    >
                      ⭐
                    </button>
                  ))}
                </div>
                {form.settings.showRating && selectedRating === 0 && (
                  <p className="mt-1 text-sm text-red-600">Please select a rating</p>
                )}
              </div>
            )}

            {form.settings.showMessage && (
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  {form.settings.messageLabel}
                </label>
                <textarea
                  {...register('message')}
                  rows={4}
                  className="input"
                  placeholder="Share your thoughts..."
                />
              </div>
            )}

            {form.settings.requireEmail && (
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Email Address *
                </label>
                <input
                  {...register('userEmail', {
                    required: form.settings.requireEmail ? 'Email is required' : false,
                    pattern: {
                      value: /^\S+@\S+$/i,
                      message: 'Invalid email address',
                    },
                  })}
                  type="email"
                  className="input"
                  placeholder="your@email.com"
                />
                {errors.userEmail && (
                  <p className="mt-1 text-sm text-red-600">{errors.userEmail.message}</p>
                )}
              </div>
            )}

            {submitMutation.error && (
              <div className="bg-red-50 border border-red-200 text-red-600 px-4 py-3 rounded-md">
                Failed to submit feedback. Please try again.
              </div>
            )}

            <button
              type="submit"
              disabled={submitMutation.isPending}
              className="btn btn-primary w-full"
            >
              {submitMutation.isPending ? 'Submitting...' : form.settings.submitButtonText}
            </button>
          </form>
        </div>
      </div>
    </div>
  )
}
