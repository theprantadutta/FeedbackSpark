'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import Link from 'next/link'
import { Edit, ExternalLink, Copy, Trash2, Download } from 'lucide-react'
import { formsApi, feedbackApi } from '@/lib/api'
import { formatDate, formatRating } from '@/lib/utils'

export default function FormDetailsPage({ params }: { params: { id: string } }) {
  const [copiedEmbedCode, setCopiedEmbedCode] = useState(false)
  const [feedbackPage, setFeedbackPage] = useState(1)
  const queryClient = useQueryClient()

  const { data: form, isLoading: formLoading } = useQuery({
    queryKey: ['form', params.id],
    queryFn: () => formsApi.getById(params.id).then(res => res.data),
  })

  const { data: feedbackData, isLoading: feedbackLoading } = useQuery({
    queryKey: ['feedback', params.id, feedbackPage],
    queryFn: () => feedbackApi.getFormFeedback(params.id, { page: feedbackPage, pageSize: 10 }).then(res => res.data),
    enabled: !!form,
  })

  const deleteFeedbackMutation = useMutation({
    mutationFn: (feedbackId: string) => feedbackApi.delete(feedbackId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['feedback', params.id] })
      queryClient.invalidateQueries({ queryKey: ['form', params.id] })
    },
  })

  const copyEmbedCode = () => {
    if (!form) return
    
    const embedCode = `<script src="${process.env.NEXT_PUBLIC_API_URL}/widget.js" data-form-id="${form.publicId}"></script>`
    navigator.clipboard.writeText(embedCode)
    setCopiedEmbedCode(true)
    setTimeout(() => setCopiedEmbedCode(false), 2000)
  }

  const copyPublicUrl = () => {
    if (!form) return
    
    const publicUrl = `${window.location.origin}/widget/${form.publicId}`
    navigator.clipboard.writeText(publicUrl)
  }

  const handleDeleteFeedback = async (feedbackId: string) => {
    if (confirm('Are you sure you want to delete this feedback?')) {
      deleteFeedbackMutation.mutate(feedbackId)
    }
  }

  if (formLoading) {
    return <div>Loading...</div>
  }

  if (!form) {
    return <div>Form not found</div>
  }

  return (
    <div>
      {/* Header */}
      <div className="flex justify-between items-start mb-8">
        <div>
          <h1 className="text-3xl font-bold text-gray-900">{form.title}</h1>
          <p className="text-gray-600 mt-1">{form.description}</p>
          <div className="flex items-center space-x-4 mt-4">
            <span className={`inline-flex px-2 py-1 text-xs font-semibold rounded-full ${
              form.isActive 
                ? 'bg-green-100 text-green-800' 
                : 'bg-red-100 text-red-800'
            }`}>
              {form.isActive ? 'Active' : 'Inactive'}
            </span>
            <span className="text-sm text-gray-500">
              Created {formatDate(form.createdAt)}
            </span>
            <span className="text-sm text-gray-500">
              Public ID: {form.publicId}
            </span>
          </div>
        </div>
        
        <div className="flex space-x-2">
          <Link
            href={`/dashboard/forms/${form.id}/edit`}
            className="btn btn-outline"
          >
            <Edit className="w-4 h-4 mr-2" />
            Edit
          </Link>
          <Link
            href={`/widget/${form.publicId}`}
            target="_blank"
            className="btn btn-outline"
          >
            <ExternalLink className="w-4 h-4 mr-2" />
            Preview
          </Link>
        </div>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
        <div className="card">
          <h3 className="text-lg font-semibold text-gray-900 mb-2">Total Feedback</h3>
          <p className="text-3xl font-bold text-primary-600">{form.feedbackCount}</p>
        </div>
        <div className="card">
          <h3 className="text-lg font-semibold text-gray-900 mb-2">Average Rating</h3>
          <p className="text-3xl font-bold text-yellow-600">{form.averageRating.toFixed(1)}</p>
        </div>
        <div className="card">
          <h3 className="text-lg font-semibold text-gray-900 mb-2">Response Rate</h3>
          <p className="text-3xl font-bold text-green-600">--</p>
          <p className="text-sm text-gray-500">Coming soon</p>
        </div>
      </div>

      {/* Integration */}
      <div className="card mb-8">
        <h2 className="text-xl font-semibold mb-4">Integration</h2>
        <div className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Public URL
            </label>
            <div className="flex">
              <input
                type="text"
                value={`${window.location.origin}/widget/${form.publicId}`}
                readOnly
                className="input flex-1 mr-2"
              />
              <button
                onClick={copyPublicUrl}
                className="btn btn-outline"
              >
                <Copy className="w-4 h-4" />
              </button>
            </div>
          </div>
          
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Embed Code
            </label>
            <div className="flex">
              <textarea
                value={`<script src="${process.env.NEXT_PUBLIC_API_URL}/widget.js" data-form-id="${form.publicId}"></script>`}
                readOnly
                rows={2}
                className="input flex-1 mr-2 font-mono text-sm"
              />
              <button
                onClick={copyEmbedCode}
                className="btn btn-outline"
                title={copiedEmbedCode ? "Copied!" : "Copy to clipboard"}
              >
                <Copy className="w-4 h-4" />
              </button>
            </div>
          </div>
        </div>
      </div>

      {/* Feedback List */}
      <div className="card">
        <div className="flex justify-between items-center mb-6">
          <h2 className="text-xl font-semibold">Recent Feedback</h2>
          <button className="btn btn-outline">
            <Download className="w-4 h-4 mr-2" />
            Export
          </button>
        </div>

        {feedbackLoading ? (
          <div>Loading feedback...</div>
        ) : feedbackData && feedbackData.items.length > 0 ? (
          <div className="space-y-4">
            {feedbackData.items.map((feedback: any) => (
              <div key={feedback.id} className="border border-gray-200 rounded-lg p-4">
                <div className="flex justify-between items-start mb-2">
                  <div className="flex items-center space-x-2">
                    <span className="text-lg">{formatRating(feedback.rating)}</span>
                    <span className="text-sm text-gray-500">
                      {formatDate(feedback.createdAt)}
                    </span>
                    {feedback.userEmail && (
                      <span className="text-sm text-gray-500">
                        from {feedback.userEmail}
                      </span>
                    )}
                  </div>
                  <button
                    onClick={() => handleDeleteFeedback(feedback.id)}
                    className="text-red-600 hover:text-red-800"
                    disabled={deleteFeedbackMutation.isPending}
                  >
                    <Trash2 className="w-4 h-4" />
                  </button>
                </div>
                {feedback.message && (
                  <p className="text-gray-700">{feedback.message}</p>
                )}
              </div>
            ))}

            {/* Pagination */}
            {feedbackData.totalPages > 1 && (
              <div className="flex justify-center space-x-2 mt-6">
                <button
                  onClick={() => setFeedbackPage(Math.max(1, feedbackPage - 1))}
                  disabled={feedbackPage === 1}
                  className="btn btn-outline"
                >
                  Previous
                </button>
                <span className="flex items-center px-4 py-2 text-sm text-gray-700">
                  Page {feedbackPage} of {feedbackData.totalPages}
                </span>
                <button
                  onClick={() => setFeedbackPage(Math.min(feedbackData.totalPages, feedbackPage + 1))}
                  disabled={feedbackPage === feedbackData.totalPages}
                  className="btn btn-outline"
                >
                  Next
                </button>
              </div>
            )}
          </div>
        ) : (
          <div className="text-center py-12">
            <div className="text-gray-400 text-6xl mb-4">💬</div>
            <h3 className="text-lg font-medium text-gray-900 mb-2">No feedback yet</h3>
            <p className="text-gray-500 mb-6">
              Share your form to start collecting feedback from your users.
            </p>
            <button
              onClick={copyPublicUrl}
              className="btn btn-primary"
            >
              Copy Public URL
            </button>
          </div>
        )}
      </div>
    </div>
  )
}
