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
	/// GolfAdvancedSwingInterpreterEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// Default of GolfSwingInterpreterEntityData.AllowBackswingHold: false in Talladega.<br/>
	/// </remarks>
	public interface IGolfAdvancedSwingInterpreterEntityData :
		IGolfSwingInterpreterEntityData
	{
		/// <remarks>
		/// DifficultySettings: 'GolfAdvancedSwingDifficultySettings[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfAdvancedSwingDifficultySettings> DifficultySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSwingStrengthPercentage: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.15 in Talladega.<br/>
		/// </remarks>
		float MinSwingStrengthPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSwingLengthPercentage: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.25 in Talladega.<br/>
		/// </remarks>
		float MinSwingLengthPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
