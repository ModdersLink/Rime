///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ContextConditions, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IContextConditions
	{
		/// <remarks>
		/// AdditionalConditions: 'ContextConditions[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IContextConditions> AdditionalConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraWeights: 'CameraWeights[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ICameraWeights> CameraWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurContext: 'ContextType' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ContextType CurContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurComparison: 'ContextComparisons' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ContextComparisons CurComparison
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextValue: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float ContextValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
