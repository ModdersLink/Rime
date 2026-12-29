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
	/// DefensiveInfo, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IDefensiveInfo
	{
		/// <remarks>
		/// Label: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string Label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Effects: 'GamePlanEffect[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGamePlanEffect> Effects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImageId: 'GamePlanImage' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		GamePlanImage ImageId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'DefensiveGamePlan' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		DefensiveGamePlan Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
