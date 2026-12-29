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
	/// PathfindingLevelDescriptionComponent, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IPathfindingLevelDescriptionComponent :
		ISubWorldDataComponent,
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// LoadingRadius: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 100.0 in Contact, DAI.<br/>
		/// </remarks>
		float LoadingRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UrgentLoadingRadius: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 10.0 in Contact, DAI.<br/>
		/// </remarks>
		float UrgentLoadingRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnloadingTimeout: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 1.0 in Contact, DAI.<br/>
		/// </remarks>
		float UnloadingTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
