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
	/// ApplyAffectorsProjectileBehaviourComponentData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IApplyAffectorsProjectileBehaviourComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// ApplyAffectorInputs: 'ApplyAffectorInput[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IApplyAffectorInput?> ApplyAffectorInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveAffectorsOnDestroy: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool RemoveAffectorsOnDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
