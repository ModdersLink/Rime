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
	/// ResupplyComponentData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IResupplyComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// ResupplyAffector: 'ApplyAffectorInput' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IApplyAffectorInput? ResupplyAffector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResupplyVOThresholdsData: 'ResupplyVOThresholds' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IResupplyVOThresholds? ResupplyVOThresholdsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
