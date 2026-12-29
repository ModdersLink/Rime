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
	/// SectorRetreatEntityData, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface ISectorRetreatEntityData :
		IEntityData
	{
		/// <remarks>
		/// Team: 'TeamId' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 2 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardSuccessfulRetreat: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool AwardSuccessfulRetreat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeAllowedInSurrounding: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool ExcludeAllowedInSurrounding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowReturnToPreviousArea: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool AllowReturnToPreviousArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
