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
	/// GolfClubItemData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// Default of GolfEquipmentElement.ItemTileType: 1 in Talladega.<br/>
	/// </remarks>
	public interface IGolfClubItemData :
		IGolfEquipmentElement
	{
		/// <remarks>
		/// Grip: 'GolfClubPartItemData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfClubPartItemData? Grip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shaft: 'GolfClubPartItemData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfClubPartItemData? Shaft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquippedLoft: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string EquippedLoft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'GolfPerformanceItemData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfPerformanceItemData? Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Head: 'GolfClubPartItemData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfClubPartItemData? Head
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubIndex: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int ClubIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubType: 'GolfClubItemType' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		GolfClubItemType ClubType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
