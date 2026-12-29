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
	/// BWCSMAction_SendCannonTargetPoint, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBWCSMAction_SendCannonTargetPoint :
		IBWCSMAction
	{
		/// <remarks>
		/// Entity: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourcePosition: 'Vector3Provider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IVector3Provider? SourcePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPosition: 'Vector3Provider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IVector3Provider? TargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetPointDistance: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 70.0 in Beyond.<br/>
		/// </remarks>
		float MaxTargetPointDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
