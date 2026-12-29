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
	/// UISoldierMetaData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IUISoldierMetaData :
		IUIItemMetaDataBase
	{
		/// <remarks>
		/// KillerName: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string KillerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreboardIcon: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string ScoreboardIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorTargetData: 'UISpectatorTargetMetaData' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { SnappedUpDownRotationOffset: 0.2, HeightOffset: 1.0, MinDistance: 2.0, MaxDistance: 5.0, VehicleWeaponEntry: 0, UseShootSpace: true, Allow1P: true, InterpolatePosition: true } in Whiteshark.<br/>
		/// </remarks>
		IUISpectatorTargetMetaData SpectatorTargetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHero: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool IsHero
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAI: 'Boolean' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: false in Whiteshark.<br/>
		/// </remarks>
		bool IsAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
