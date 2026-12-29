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
	/// HasLineOfSightCondition, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IHasLineOfSightCondition :
		IBoolProvider
	{
		/// <remarks>
		/// TestId: 'SenseVisionTestId' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2 in Contact.<br/>
		/// </remarks>
		SenseVisionTestId TestId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// From: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? From
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// To: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? To
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyConsiderDirectLOSToTarget: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool OnlyConsiderDirectLOSToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
