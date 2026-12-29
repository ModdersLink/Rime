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
	/// BWCSMAction_ApplyImpact, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_ApplyImpact :
		IBWCSMAction
	{
		/// <remarks>
		/// ImpactSource: 'EntityProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IEntityProvider? ImpactSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactedEntity: 'EntityProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IEntityProvider? ImpactedEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Impact: 'DA3ImpactDescriptor' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IDA3ImpactDescriptor? Impact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeTargetFromContextPartner: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool TakeTargetFromContextPartner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
