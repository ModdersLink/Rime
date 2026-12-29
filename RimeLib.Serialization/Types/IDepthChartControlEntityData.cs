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
	/// DepthChartControlEntityData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IDepthChartControlEntityData :
		IEntityData
	{
		/// <remarks>
		/// InputSubs: 'ExternalPlayerSubs' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { HomePlayerSubs: null, AwayPlayerSubs: null } in Madden25, Madden26.<br/>
		/// </remarks>
		IExternalPlayerSubs InputSubs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HomePlayerSubs: 'PlayerSub[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IPlayerSub> HomePlayerSubs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwayPlayerSubs: 'PlayerSub[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IPlayerSub> AwayPlayerSubs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPlayerInSamePositionButMultipleDepths: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool AllowPlayerInSamePositionButMultipleDepths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
