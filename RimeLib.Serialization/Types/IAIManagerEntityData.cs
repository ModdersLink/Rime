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
	/// AIManagerEntityData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IAIManagerEntityData :
		IEntityData,
		ISingletonEntityData
	{
		/// <remarks>
		/// DistributedTargetingFormula: 'DistributedTargetingFormula' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		DistributedTargetingFormula DistributedTargetingFormula
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistributedTargetingStaticPenalty: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float DistributedTargetingStaticPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingTicketType: 'AITicketType' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Id: 0 } in Morrison.<br/>
		/// </remarks>
		IAITicketType TargetingTicketType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
