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
	/// SoldierSprintSettingsData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierSprintSettingsData :
		ISoldierFOVEffect,
		IDataContainer
	{
		/// <summary>
		/// The type of SoldierSprintSettingsData.InterruptingActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;IInterruptingActionCustomRecoverTime&gt;: 'InterruptingActionCustomRecoverTime[]' from Glacier, Kingston.<br/>
		/// IList&lt;EntryInputActionEnum&gt;: 'EntryInputActionEnum[]' from NFS12, Venice.<br/>
		/// </remarks>
		public union InterruptingActionsUnion(IList<int>, IList<IInterruptingActionCustomRecoverTime>, IList<EntryInputActionEnum>);

		/// <remarks>
		/// RecoverTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RecoverTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintToProneRecoverTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SprintToProneRecoverTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSpeedForSprintSlide: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 2.5 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float MinSpeedForSprintSlide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterruptingActions: 'Int32[]' in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark, 'InterruptingActionCustomRecoverTime[]' in Glacier, Kingston, 'EntryInputActionEnum[]' in NFS12, Venice.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		InterruptingActionsUnion InterruptingActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fov: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 65.0 in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float Fov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FovInDelay: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float FovInDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FovInTime: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.3 in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float FovInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FovOutDelay: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float FovOutDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FovOutTime: 'Float32' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.2 in Contact, Havana, Incom, NFS12, PVZGW1, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		new float FovOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintInterruptRecoverTime: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float SprintInterruptRecoverTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb2204a35: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.5 in Kingston.<br/>
		/// </remarks>
		float _field_0xb2204a35
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterruptingActionsList: 'InterruptingActionsData[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IInterruptingActionsData> InterruptingActionsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
