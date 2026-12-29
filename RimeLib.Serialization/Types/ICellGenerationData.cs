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
	/// CellGenerationData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICellGenerationData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MaximumConcurrentRaycast: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 75 in Contact.<br/>
		/// </remarks>
		int MaximumConcurrentRaycast
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CellGenerationRaycastLength: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float CellGenerationRaycastLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverGeneration: 'CoverGenerationData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICoverGenerationData? CoverGeneration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
