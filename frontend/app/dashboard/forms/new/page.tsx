'use client'

import { useState } from 'react'
import { useRouter } from 'next/navigation'
import { useForm } from 'react-hook-form'
import { useMutation } from '@tanstack/react-query'
import { formsApi } from '@/lib/api'

interface FormData {
  title: string
  description: string
  settings: {
    requireEmail: boolean
    allowAnonymous: boolean
    thankYouMessage: string
    showRating: boolean
    ratingLabel: string
    showMessage: boolean
    messageLabel: string
    submitButtonText: string
  }
}

export default function NewFormPage() {
  const [isLoading, setIsLoading] = useState(false)
  const router = useRouter()

  const {
    register,
    handleSubmit,
    watch,
    formState: { errors },
  } = useForm<FormData>({
    defaultValues: {
      settings: {
        requireEmail: false,
        allowAnonymous: true,
        thankYouMessage: 'Thank you for your feedback!',
        showRating: true,
        ratingLabel: 'How would you rate your experience?',
        showMessage: true,
        messageLabel: 'Tell us more about your experience',
        submitButtonText: 'Submit Feedback',
      },
    },
  })

  const createMutation = useMutation({
    mutationFn: (data: FormData) => formsApi.create(data),
    onSuccess: (response) => {
      router.push(`/dashboard/forms/${response.data.id}`)
    },
  })

  const onSubmit = async (data: FormData) => {
    setIsLoading(true)
    try {
      await createMutation.mutateAsync(data)
    } catch (error) {
      console.error('Failed to create form:', error)
    } finally {
      setIsLoading(false)
    }
  }

  const watchedSettings = watch('settings')

  return (
    <div>
      <div className="mb-8">
        <h1 className="text-3xl font-bold text-gray-900">Create New Form</h1>
        <p className="text-gray-600">Set up your feedback form with custom settings</p>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
        {/* Form Builder */}
        <div className="card">
          <h2 className="text-xl font-semibold mb-6">Form Settings</h2>
          
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Form Title *
              </label>
              <input
                {...register('title', { required: 'Title is required' })}
                type="text"
                className="input"
                placeholder="e.g., Customer Satisfaction Survey"
              />
              {errors.title && (
                <p className="mt-1 text-sm text-red-600">{errors.title.message}</p>
              )}
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Description
              </label>
              <textarea
                {...register('description')}
                rows={3}
                className="input"
                placeholder="Brief description of what this form is for"
              />
            </div>

            <div className="space-y-4">
              <h3 className="text-lg font-medium text-gray-900">Display Settings</h3>
              
              <div className="flex items-center">
                <input
                  {...register('settings.showRating')}
                  type="checkbox"
                  className="h-4 w-4 text-primary-600 focus:ring-primary-500 border-gray-300 rounded"
                />
                <label className="ml-2 block text-sm text-gray-900">
                  Show rating field
                </label>
              </div>

              {watchedSettings.showRating && (
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">
                    Rating Label
                  </label>
                  <input
                    {...register('settings.ratingLabel')}
                    type="text"
                    className="input"
                  />
                </div>
              )}

              <div className="flex items-center">
                <input
                  {...register('settings.showMessage')}
                  type="checkbox"
                  className="h-4 w-4 text-primary-600 focus:ring-primary-500 border-gray-300 rounded"
                />
                <label className="ml-2 block text-sm text-gray-900">
                  Show message field
                </label>
              </div>

              {watchedSettings.showMessage && (
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">
                    Message Label
                  </label>
                  <input
                    {...register('settings.messageLabel')}
                    type="text"
                    className="input"
                  />
                </div>
              )}

              <div className="flex items-center">
                <input
                  {...register('settings.requireEmail')}
                  type="checkbox"
                  className="h-4 w-4 text-primary-600 focus:ring-primary-500 border-gray-300 rounded"
                />
                <label className="ml-2 block text-sm text-gray-900">
                  Require email address
                </label>
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Submit Button Text
                </label>
                <input
                  {...register('settings.submitButtonText')}
                  type="text"
                  className="input"
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Thank You Message
                </label>
                <textarea
                  {...register('settings.thankYouMessage')}
                  rows={2}
                  className="input"
                />
              </div>
            </div>

            <div className="flex justify-end space-x-4">
              <button
                type="button"
                onClick={() => router.back()}
                className="btn btn-secondary"
              >
                Cancel
              </button>
              <button
                type="submit"
                disabled={isLoading}
                className="btn btn-primary"
              >
                {isLoading ? 'Creating...' : 'Create Form'}
              </button>
            </div>
          </form>
        </div>

        {/* Preview */}
        <div className="card">
          <h2 className="text-xl font-semibold mb-6">Preview</h2>
          
          <div className="border border-gray-200 rounded-lg p-6 bg-gray-50">
            <h3 className="text-lg font-semibold mb-2">
              {watch('title') || 'Form Title'}
            </h3>
            {watch('description') && (
              <p className="text-gray-600 mb-4">{watch('description')}</p>
            )}

            {watchedSettings.showRating && (
              <div className="mb-4">
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  {watchedSettings.ratingLabel}
                </label>
                <div className="flex space-x-2">
                  {[1, 2, 3, 4, 5].map((star) => (
                    <button
                      key={star}
                      type="button"
                      className="text-2xl text-gray-300 hover:text-yellow-400"
                    >
                      ⭐
                    </button>
                  ))}
                </div>
              </div>
            )}

            {watchedSettings.showMessage && (
              <div className="mb-4">
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  {watchedSettings.messageLabel}
                </label>
                <textarea
                  rows={3}
                  className="input"
                  placeholder="Your feedback..."
                  disabled
                />
              </div>
            )}

            {watchedSettings.requireEmail && (
              <div className="mb-4">
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Email Address *
                </label>
                <input
                  type="email"
                  className="input"
                  placeholder="your@email.com"
                  disabled
                />
              </div>
            )}

            <button
              type="button"
              className="btn btn-primary w-full"
              disabled
            >
              {watchedSettings.submitButtonText}
            </button>
          </div>
        </div>
      </div>
    </div>
  )
}
