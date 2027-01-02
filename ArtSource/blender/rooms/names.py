"""Which of our pieces stands for one of today's picture names (p_<look>_<n>) on the open maps: pack_over.py. Names as in the world atlas; a family of ours in the same order."""
import re, ward as W, depths as D, things as T, shells as SH, outdoors as O, landmarks
SAME = dict(bathtub='bathtub2_s', wardrobe='wardrobe2_s', kitchensink='ksink_s', kitchencounter='kcounter_s', toilet='wc_s', washbasin='basin_s', fridge='kfridge_s', barcounter='bar', engine='engine1', odesk='officedesk', ochair='ochair_fn', labtable='tablelab', fridge_lab='coldcase', centrifuge='centri', tank='vtank', terminal='opc', console='opc', machine1='machine', footlocker='stash_footlocker', bedframe='bunkbed', stafftable='officedesk', odesk_fn='officedesk', fence_torn='fence', fence_end='fence', tower_conc_open='tower_conc', tower_ruin='tower_conc', deck_face='deck_edge', deck_rail='fence', burntgear='burntgear', wreck='wreck', shopcounter='shopcounter', light='light', container='crate', pillar='pillar_conc', bed='bed2_s', rock='rock', stall='stall_blue', storesign='stationsign', escalator='stairs', escalatorseg='stairs', escalatorlong='stairs', fittingbooth='shower', hangbag='bodybag', pipe='pipeline', liftshaft='liftdoors', stash_pda_open='stash_pda', sandbags_c='sandbags')
def count(f): return sorted((j for j in W.PROPS if re.fullmatch(re.escape(f) + r'_\d+', j)), key=lambda j: int(j.split('_')[-1]))
def family(name):
    """Today's name without its number -> our pictures, or [] if we have none."""
    b = name[2:]
    for q in (b, SAME.get(b), re.sub(r'_(c|fn|n|s)$', '', b), SAME.get(re.sub(r'_(c|fn|fe|fw|n|e|w|s)$', '', b)), re.sub(r'_(fe|fw)$', lambda m: '_' + m[1][1], b), re.sub(r'_(fe|fw|e|w|v)$', '', b), re.sub(r'_(c|fn|n)$', '', b) + '_s'):
        if q and count(q): return count(q)
        if q and q in W.PROPS: return [q]
        if q and q + '_0' in W.PROPS: return [q + '_0']
    return []
